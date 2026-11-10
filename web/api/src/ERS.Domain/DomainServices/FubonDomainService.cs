using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using ERS.DTO.Fubon;
using ERS.IDomainServices;
using ERS.IRepositories;
using ERS.QRCodeScan;
using Microsoft.Extensions.Configuration;

namespace ERS.DomainServices
{
    /// <summary>
    /// 富邦相關領域服務
    /// </summary>
    public class FubonDomainService : CommonDomainService, IFubonDomainService
    {
        /// <summary>
        /// 委託單位代號（本系統固定）
        /// </summary>
        public const string EntrustedUnitCode = "10942";

        /// <summary>
        /// 單組虛擬帳號金額上限
        /// </summary>
        public const decimal VirtualAccountAmountLimit = 30000m;

        /// <summary>
        /// ar_payment_detail.bank_account 多帳號分隔符
        /// </summary>
        public const char BankAccountSeparator = ';';

        /// <summary>
        /// 本系統虛擬帳號固定長度
        /// </summary>
        public const int VirtualAccountLength = 16;

        /// <summary>
        /// bank_acct_seq 組成長度（左補 0）
        /// </summary>
        public const int BankAcctSeqLength = 6;

        private const string DefaultBankCode = "012";
        private const string DefaultBankName = "台北富邦銀行";
        private const int BankAcctSeqMax = 999999;
        private const int QrCodeSize = 300;
        private static readonly int[] CheckDigitWeights = { 3, 7, 1 };

        private readonly IBankAcctSeqRepository _bankAcctSeqRepository;
        private readonly IConfiguration _configuration;

        /// <summary>
        /// 富邦相關領域服務
        /// </summary>
        public FubonDomainService(IBankAcctSeqRepository bankAcctSeqRepository, IConfiguration configuration)
        {
            _bankAcctSeqRepository = bankAcctSeqRepository;
            _configuration = configuration;
        }

        /// <summary>
        /// 富邦銀行代碼（appsettings Fubon:BankCode；缺省 012）
        /// </summary>
        public string BankCode
        {
            get
            {
                string value = _configuration.GetSection("Fubon:BankCode").Value;
                if (string.IsNullOrWhiteSpace(value))
                {
                    return DefaultBankCode;
                }

                return value.Trim();
            }
        }

        /// <summary>
        /// 富邦銀行名稱（appsettings Fubon:BankName；缺省台北富邦銀行）
        /// </summary>
        public string BankName
        {
            get
            {
                string value = _configuration.GetSection("Fubon:BankName").Value;
                if (string.IsNullOrWhiteSpace(value))
                {
                    return DefaultBankName;
                }

                return value.Trim();
            }
        }

        /// <summary>
        /// 依流水與產生日組出 16 碼富邦虛擬帳號
        /// </summary>
        public string GenerateVirtualAccount(int bankAcctSeq, DateTime? generateDate = null)
        {
            if (bankAcctSeq < 0 || bankAcctSeq > BankAcctSeqMax)
            {
                throw new ArgumentOutOfRangeException(nameof(bankAcctSeq), "bank_acct_seq must be 0~999999");
            }

            DateTime date = generateDate ?? DateTime.Now;
            string mmdd = date.ToString("MMdd", CultureInfo.InvariantCulture);
            string seqText = bankAcctSeq.ToString("D" + BankAcctSeqLength, CultureInfo.InvariantCulture);
            string body = EntrustedUnitCode + mmdd + seqText;
            return body + ComputeCheckDigit(body);
        }

        /// <summary>
        /// 金額逾 3 萬先拆帳，再依對應流水一次產生多組虛擬帳號與 TWQRP
        /// </summary>
        public IReadOnlyList<FubonVirtualAccountItemDto> GenerateVirtualAccounts(
            decimal amount,
            IReadOnlyList<int> bankAcctSeqs,
            DateTime? generateDate = null)
        {
            IReadOnlyList<decimal> splitAmounts = SplitPaymentAmounts(amount);
            if (bankAcctSeqs == null || bankAcctSeqs.Count != splitAmounts.Count)
            {
                throw new ArgumentException(
                    "bankAcctSeqs count must equal split amount count",
                    nameof(bankAcctSeqs));
            }

            var items = new List<FubonVirtualAccountItemDto>();
            for (int i = 0; i < splitAmounts.Count; i++)
            {
                int seq = bankAcctSeqs[i];
                string bankAccount = GenerateVirtualAccount(seq, generateDate);
                decimal itemAmount = splitAmounts[i];
                items.Add(BuildItem(bankAccount, itemAmount, seq));
            }

            return items;
        }

        /// <summary>
        /// 規則 M：由委託單位代號 + 繳款人識別碼計算檢查碼
        /// </summary>
        public string ComputeCheckDigit(string digitsWithoutCheck)
        {
            if (string.IsNullOrWhiteSpace(digitsWithoutCheck))
            {
                throw new ArgumentException("Check digit source is empty", nameof(digitsWithoutCheck));
            }

            string source = digitsWithoutCheck.Trim();
            if (source.Any(ch => !char.IsDigit(ch)))
            {
                throw new ArgumentException("Check digit source must be numeric", nameof(digitsWithoutCheck));
            }

            int sum = 0;
            for (int i = 0; i < source.Length; i++)
            {
                int digit = source[i] - '0';
                int weight = CheckDigitWeights[i % CheckDigitWeights.Length];
                sum += digit * weight;
            }

            int onesDigit = sum % 10;
            if (onesDigit == 0)
            {
                return "0";
            }

            return (10 - onesDigit).ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// 檢核虛擬帳號長度與規則 M 檢查碼
        /// </summary>
        public bool IsValidVirtualAccount(string bankAccount)
        {
            if (string.IsNullOrWhiteSpace(bankAccount))
            {
                return false;
            }

            string trimmed = bankAccount.Trim();
            if (trimmed.Length < 14 || trimmed.Length > VirtualAccountLength)
            {
                return false;
            }

            if (trimmed.Any(ch => !char.IsDigit(ch)))
            {
                return false;
            }

            string body = trimmed.Substring(0, trimmed.Length - 1);
            string checkDigit = trimmed.Substring(trimmed.Length - 1);
            return ComputeCheckDigit(body) == checkDigit;
        }

        /// <summary>
        /// 依 3 萬上限拆分繳款金額（末筆為餘額）
        /// </summary>
        public IReadOnlyList<decimal> SplitPaymentAmounts(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than 0");
            }

            var amounts = new List<decimal>();
            decimal remaining = amount;
            while (remaining > VirtualAccountAmountLimit)
            {
                amounts.Add(VirtualAccountAmountLimit);
                remaining -= VirtualAccountAmountLimit;
            }

            amounts.Add(remaining);
            return amounts;
        }

        /// <summary>
        /// 多組虛擬帳號以分號串成 ar_payment_detail.bank_account
        /// </summary>
        public string JoinBankAccounts(IEnumerable<string> bankAccounts)
        {
            if (bankAccounts == null)
            {
                return string.Empty;
            }

            List<string> values = bankAccounts
                .Where(item => !string.IsNullOrWhiteSpace(item))
                .Select(item => item.Trim())
                .ToList();
            return string.Join(BankAccountSeparator, values);
        }

        /// <summary>
        /// 由 bank_account 以分號拆出虛擬帳號清單
        /// </summary>
        public IReadOnlyList<string> ParseBankAccounts(string bankAccount)
        {
            if (string.IsNullOrWhiteSpace(bankAccount))
            {
                return Array.Empty<string>();
            }

            return bankAccount
                .Split(new[] { BankAccountSeparator }, StringSplitOptions.RemoveEmptyEntries)
                .Select(item => item.Trim())
                .Where(item => item.Length > 0)
                .ToList();
        }

        /// <summary>
        /// 組成可開啟富邦 App 轉帳的 TWQRP 字串
        /// </summary>
        public string BuildTwqrpPayload(decimal amount, string virtualAccount)
        {
            if (string.IsNullOrWhiteSpace(virtualAccount))
            {
                throw new ArgumentException("Virtual account is empty", nameof(virtualAccount));
            }

            string account = virtualAccount.Trim();
            string amountText = FormatTwqrpAmount(amount);
            return $"TWQRP://個人轉帳/158/02/V1?D1={amountText}&D6={account}&D5={BankCode}";
        }

        /// <summary>
        /// 由明細金額與已存 bank_account 還原各帳號的 TWQRP（金額依 3 萬拆帳對齊）
        /// </summary>
        public IReadOnlyList<FubonVirtualAccountItemDto> BuildTwqrpItems(decimal detailAmount, string bankAccount)
        {
            IReadOnlyList<string> accounts = ParseBankAccounts(bankAccount);
            if (accounts.Count == 0)
            {
                throw new ArgumentException("bank_account has no virtual account", nameof(bankAccount));
            }

            IReadOnlyList<decimal> splitAmounts = SplitPaymentAmounts(detailAmount);
            if (accounts.Count != splitAmounts.Count)
            {
                throw new InvalidOperationException(
                    "bank_account count does not match amount split count");
            }

            var items = new List<FubonVirtualAccountItemDto>();
            for (int i = 0; i < accounts.Count; i++)
            {
                string account = accounts[i];
                items.Add(BuildItem(account, splitAmounts[i], ParseBankAcctSeq(account)));
            }

            return items;
        }

        /// <summary>
        /// 將 TWQRP 字串轉成 QR Code PNG
        /// </summary>
        public byte[] GenerateQrCodePng(string payload)
        {
            if (string.IsNullOrWhiteSpace(payload))
            {
                throw new ArgumentException("QR payload is empty", nameof(payload));
            }

            return QrCodePngWriter.WritePng(payload, QrCodeSize);
        }

        /// <summary>
        /// 取得下一號 bank_acct_seq
        /// </summary>
        public async Task<int> NextBankAcctSeq()
        {
            return await _bankAcctSeqRepository.NextAsync();
        }

        /// <summary>
        /// 組出單筆虛擬帳號與 TWQRP 結果
        /// </summary>
        private FubonVirtualAccountItemDto BuildItem(string bankAccount, decimal amount, int bankAcctSeq)
        {
            return new FubonVirtualAccountItemDto
            {
                BankAccount = bankAccount,
                Amount = amount,
                BankAcctSeq = bankAcctSeq,
                CheckDigit = bankAccount.Substring(bankAccount.Length - 1),
                TwqrpPayload = BuildTwqrpPayload(amount, bankAccount)
            };
        }

        /// <summary>
        /// 由 16 碼虛擬帳號取出 bank_acct_seq（第 10~15 碼）
        /// </summary>
        private static int ParseBankAcctSeq(string bankAccount)
        {
            if (string.IsNullOrEmpty(bankAccount) || bankAccount.Length != VirtualAccountLength)
            {
                return 0;
            }

            string seqText = bankAccount.Substring(9, BankAcctSeqLength);
            if (!int.TryParse(seqText, NumberStyles.None, CultureInfo.InvariantCulture, out int seq))
            {
                return 0;
            }

            return seq;
        }

        /// <summary>
        /// TWQRP D1 以分為單位（元 × 100），掃碼金額才與繳款金額一致
        /// </summary>
        private static string FormatTwqrpAmount(decimal amount)
        {
            decimal cents = decimal.Round(amount * 100m, 0, MidpointRounding.AwayFromZero);
            return cents.ToString("0", CultureInfo.InvariantCulture);
        }
    }
}
