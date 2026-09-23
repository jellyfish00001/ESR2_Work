using ERS.DTO.Application;
using ERS.DTO.ApprovalFlow;
using ERS.DTO.MobileSign;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;

namespace ERS.DomainServices
{
    // Uber 手機簽核：組表頭／明細／分攤畫面
    public static class UberMobileSignXmlHelper
    {
        // 申請原因選項（對齊 sign-uber-fare／constant.ts reasonList）
        // WIH 預設：公出、(宿舍)/(外站)交通車無法搭乘、其他
        private static readonly string[] ReasonListWihDefault =
        {
            "BusinessTrip",
            "DormitoryShuttleBusUnavailable",
            "OuterStationShuttleBusUnavailable",
            "Other"
        };

        // WIH · 交通車無法搭乘
        private static readonly string[] ReasonListWihFullShuttle =
        {
            "DormitoryShuttleBusUnavailable",
            "OuterStationShuttleBusUnavailable",
            "Other"
        };

        // WIH · 一般車資
        private static readonly string[] ReasonListWihGeneralBusiness =
        {
            "BusinessTrip",
            "Other"
        };

        // 非 WIH · 交通車無法搭乘：滿載／因故未到（非路線名稱）
        private static readonly string[] ReasonListFullShuttle =
        {
            "TheShuttleBusWasFull",
            "TheShuttleBusDidNotArrive"
        };

        // 非 WIH · 一般車資：假日加班、公出、其他
        private static readonly string[] ReasonListGeneralBusiness =
        {
            "HolidayOvertime",
            "BusinessTrip",
            "Other"
        };

        // 下拉選項：Value＝回傳值，Label＝畫面上看到的文字
        public sealed class RadioOption
        {
            public string Value { get; set; }
            public string Label { get; set; }
        }

        // 申請人步驟才可編輯
        public static bool IsApplicantEditableStep(string stepName)
        {
            if (string.IsNullOrWhiteSpace(stepName))
            {
                return false;
            }

            if (string.Equals(stepName, ERSConsts.FinanceSignType.UberApplyer.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Equals(stepName, ERSConsts.FinanceSignType.ApplicantSupplement.ToValue(), StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        // 是否 WIH 公司
        public static bool IsWihCompany(string company)
        {
            return string.Equals(company, "WIH", StringComparison.OrdinalIgnoreCase);
        }

        // 組表頭（有資料先帶出；申請人步驟可改）
        // MCP：INPUTBOX 須包在 LIST/Row/col 內；RADIOCHECK 不可巢狀於 LIST，須與 LIST 平級且用 checkitem
        public static IReadOnlyList<XElement> GenerateFormSections(
            CashUberHeadDto uberHead,
            ApprovalFlowDto sign,
            IStringLocalizer L,
            IReadOnlyList<RadioOption> buslineOptions)
        {
            bool isWih = IsWihCompany(uberHead?.company);
            string program = uberHead?.Program ?? string.Empty;
            bool editable = IsApplicantEditableStep(sign?.stepname); // 可否編輯

            string fullShuttle = ERSConsts.UberProgram.FULL_SHUTTLE.ToValue();       // 交通車無法搭乘
            string generalBusiness = ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue(); // 一般車資
            string domesticTrip = ERSConsts.UberProgram.DOMESTIC_TRIP.ToValue();   // 國內出差

            // 哪些欄位要顯示
            bool showProjectCode = isWih || !string.Equals(program, fullShuttle, StringComparison.Ordinal);
            bool showApplicationReason =
                isWih
                || string.Equals(program, fullShuttle, StringComparison.Ordinal)
                || string.Equals(program, generalBusiness, StringComparison.Ordinal)
                || string.Equals(program, domesticTrip, StringComparison.Ordinal);

            //  非 WIH Program = 國內出差
            bool applicationReasonAsInput =
                !isWih && string.Equals(program, domesticTrip, StringComparison.Ordinal);

            //  非 WIH Program = 交通車無法搭乘
            bool applicationReasonFromBusline =
                !isWih && string.Equals(program, fullShuttle, StringComparison.Ordinal);

            bool showPassengers =
                isWih || string.Equals(program, fullShuttle, StringComparison.Ordinal);
            bool showRemarks =
                isWih || string.Equals(program, generalBusiness, StringComparison.Ordinal);
            bool showBusline =
                !isWih && string.Equals(program, fullShuttle, StringComparison.Ordinal);
            bool showBusinessTripNo =
                !isWih && string.Equals(program, domesticTrip, StringComparison.Ordinal);

            // 必填（出現就要填）
            bool requireWhenShown = true;

            IReadOnlyList<RadioOption> safeBuslines = buslineOptions ?? Array.Empty<RadioOption>();
            List<XElement> radioSections = new List<XElement>();

            XElement formNode = new XElement("section",
                new XAttribute("title", L["form-details"]),
                new XAttribute("type", "LIST"));

            // 固定顯示：申請人、單號、公司、方案
            XElement rowNode = new XElement("Row",
                new XElement("col", new XAttribute("title", L["applicant-emplid"]), uberHead?.cuser ?? uberHead?.Emplid ?? string.Empty),
                new XElement("col", new XAttribute("title", L["applicant-name"]), uberHead?.Name ?? string.Empty),
                new XElement("col", new XAttribute("title", L["expense-account-no"]), uberHead?.Rno ?? string.Empty),
                new XElement("col", new XAttribute("title", L["company-code"]), uberHead?.company ?? string.Empty),
                new XElement("col", new XAttribute("title", L["program"]), program));

            // 交通車路線（先帶出現有值）
            if (showBusline)
            {
                string buslineId = uberHead?.buslineid ?? string.Empty;
                if (editable)
                {
                    // 必填；RADIOCHECK 與 LIST 平級
                    radioSections.Add(CreateRadioCheckPopup(
                        UberMobileEditableFieldsParser.KeyBusline,
                        L["busLine"],
                        safeBuslines,
                        buslineId,
                        requireWhenShown));
                }
                else
                {
                    string buslineDisplay = ResolveBuslineLabel(safeBuslines, buslineId);
                    rowNode.Add(new XElement("col", new XAttribute("title", L["busLine"]), buslineDisplay));
                }
            }

            // 出差單號（只看不改）
            if (showBusinessTripNo)
            {
                rowNode.Add(new XElement("col",
                    new XAttribute("title", L["travel-order-number"]),
                    uberHead?.BusinessTripNo ?? string.Empty));
            }

            // Project Code（先帶出現有值；非必填）
            if (showProjectCode)
            {
                string projectCode = uberHead?.ProjectCode ?? string.Empty;
                if (editable)
                {
                    // INPUTBOX 必須掛在 col 內
                    rowNode.Add(CreateInputBoxCol(
                        UberMobileEditableFieldsParser.KeyProjectCode,
                        L["project-code"],
                        projectCode,
                        mustKeyIn: false));
                }
                else
                {
                    rowNode.Add(new XElement("col", new XAttribute("title", L["project-code"]), projectCode));
                }
            }

            // 申請原因（先帶出現有值）
            if (showApplicationReason)
            {
                string reason = uberHead?.applicationReason ?? string.Empty;
                if (editable)
                {
                    if (applicationReasonAsInput)
                    {
                        // 必填；手填
                        rowNode.Add(CreateInputBoxCol(
                            UberMobileEditableFieldsParser.KeyApplicationReason,
                            L["creatReason"],
                            reason,
                            mustKeyIn: requireWhenShown));
                    }
                    else
                    {
                        // 必填；下拉＝前端寫死 i18n key（對齊 reasonList）
                        IReadOnlyList<RadioOption> reasonOptions = BuildFixedReasonOptions(isWih, program, L);
                        radioSections.Add(CreateRadioCheckPopup(
                            UberMobileEditableFieldsParser.KeyApplicationReason,
                            L["creatReason"],
                            reasonOptions,
                            reason,
                            requireWhenShown));
                    }
                }
                else
                {
                    rowNode.Add(new XElement("col",
                        new XAttribute("title", L["creatReason"]),
                        LocalizeOrKey(L, reason)));
                }
            }

            // 同車人數（0～20；沒資料預設 0）
            if (showPassengers)
            {
                string passengersText = FormatPassengers(uberHead?.passengers);
                if (editable)
                {
                    // 必填
                    IReadOnlyList<RadioOption> passengerOptions = Enumerable.Range(1, 5)
                        .Select(i =>
                        {
                            string text = i.ToString(CultureInfo.InvariantCulture);
                            return new RadioOption { Value = text, Label = text };
                        })
                        .ToList();
                    radioSections.Add(CreateRadioCheckPopup(
                        UberMobileEditableFieldsParser.KeyPassengers,
                        L["uberPassengers"],
                        passengerOptions,
                        passengersText,
                        requireWhenShown));
                }
                else
                {
                    rowNode.Add(new XElement("col",
                        new XAttribute("title", L["uberPassengers"]),
                        passengersText));
                }
            }

            // 備註
            if (showRemarks)
            {
                string remarks = uberHead?.remarks ?? string.Empty;
                string remarksTitle = BuildRemarksFieldTitle(isWih, L);
                if (editable)
                {
                    // 必填；INPUTBOX 必須掛在 col 內
                    rowNode.Add(CreateInputBoxCol(
                        UberMobileEditableFieldsParser.KeyRemarks,
                        remarksTitle,
                        remarks,
                        mustKeyIn: requireWhenShown));
                }
                else
                {
                    rowNode.Add(new XElement("col", new XAttribute("title", remarksTitle), remarks));
                }
            }

            formNode.Add(rowNode);

            // LIST 在前，RADIOCHECK 平級接在後（MCP 不允許 RADIOCHECK 巢狀於 LIST）
            List<XElement> sections = new List<XElement> { formNode };
            sections.AddRange(radioSections);
            return sections;
        }

        // 報銷描述（明細列）
        public static XElement GenerateDetailSection(
            string company,
            IReadOnlyList<CashDetailDto> details,
            IStringLocalizer L,
            Func<decimal, string, string> formatAmount)
        {
            bool isWih = IsWihCompany(company);
            XElement detailNode = new XElement("section",
                new XAttribute("title", L["reimbursement-description"]),
                new XAttribute("type", "table"));

            IReadOnlyList<CashDetailDto> safeDetails = details ?? Array.Empty<CashDetailDto>();
            foreach (CashDetailDto detail in safeDetails)
            {
                string amountText = detail.amount.HasValue
                    ? formatAmount(detail.amount.Value, detail.currency ?? "NTD")
                    : string.Empty;

                // 對齊 web：reason=billNoAndSummary、origin、destination
                string travelReason = detail.billNoAndSummary ?? string.Empty;
                string departure = detail.origin ?? string.Empty;
                string destination = detail.destination ?? string.Empty;

                XElement rowNode = new XElement("Row",
                    new XElement("col",
                        new XAttribute("title", L["travel-date"]),
                        detail.rdate?.ToString("yyyy/MM/dd") ?? string.Empty),
                    new XElement("col",
                        new XAttribute("title", L["travel-reason"]),
                        travelReason),
                    new XElement("col",
                        new XAttribute("title", L["departure"]),
                        departure),
                    new XElement("col",
                        new XAttribute("title", L["destination"]),
                        destination),
                    new XElement("col",
                        new XAttribute("title", L["Amount"]),
                        amountText));

                // WIH 不顯示掛賬部門（改看分攤）
                if (!isWih)
                {
                    rowNode.Add(new XElement("col",
                        new XAttribute("title", L["expense-accounting-department"]),
                        FormatDeptIdForDisplay(detail.deptid)));
                }

                rowNode.Add(new XElement("col",
                    new XAttribute("title", L["traveler-id"]),
                    detail.cuser ?? string.Empty));
                rowNode.Add(new XElement("col",
                    new XAttribute("title", L["traveler-name"]),
                    detail.Passenger ?? string.Empty));

                detailNode.Add(rowNode);
            }

            return detailNode;
        }

        // 費用歸屬部門分攤（僅 WIH）— deptid JSON 來源同 web
        public static XElement GenerateShareDeptSection(
            string company,
            IReadOnlyList<CashDetailDto> details,
            IStringLocalizer L,
            Func<decimal, string, string> formatAmount)
        {
            if (!IsWihCompany(company))
            {
                return null;
            }

            List<ShareDeptRow> rows = ExpandShareDeptRowsFromCashDetails(details);
            if (rows.Count == 0)
            {
                return null;
            }

            XElement shareNode = new XElement("section",
                new XAttribute("title", L["title.share-dept"]),
                new XAttribute("type", "table"));

            foreach (ShareDeptRow row in rows)
            {
                shareNode.Add(new XElement("Row",
                    new XElement("col", new XAttribute("title", L["Deptid"]), row.DeptId),
                    new XElement("col",
                        new XAttribute("title", L["percent"]),
                        row.Percent.ToString(CultureInfo.InvariantCulture)),
                    new XElement("col",
                        new XAttribute("title", L["Amount"]),
                        formatAmount(row.Amount, "NTD"))));
            }

            return shareNode;
        }

        // 固定申請原因下拉（對齊 sign-uber-fare updateDynamicFields）
        private static IReadOnlyList<RadioOption> BuildFixedReasonOptions(bool isWih, string program, IStringLocalizer L)
        {
            IReadOnlyList<string> keys;
            string fullShuttle = ERSConsts.UberProgram.FULL_SHUTTLE.ToValue();
            string generalBusiness = ERSConsts.UberProgram.GENERAL_BUSINESS.ToValue();

            if (isWih)
            {
                if (string.Equals(program, fullShuttle, StringComparison.Ordinal))
                {
                    keys = ReasonListWihFullShuttle;
                }
                else if (string.Equals(program, generalBusiness, StringComparison.Ordinal))
                {
                    keys = ReasonListWihGeneralBusiness;
                }
                else
                {
                    keys = ReasonListWihDefault;
                }
            }
            else if (string.Equals(program, fullShuttle, StringComparison.Ordinal))
            {
                keys = ReasonListFullShuttle;
            }
            else if (string.Equals(program, generalBusiness, StringComparison.Ordinal))
            {
                keys = ReasonListGeneralBusiness;
            }
            else
            {
                keys = Array.Empty<string>();
            }

            return keys
                .Select(key => new RadioOption { Value = key, Label = LocalizeOrKey(L, key) })
                .ToList();
        }

        // LIST/Row 內的文字輸入：必須包在 col 裡（MCP SAMPLE）
        private static XElement CreateInputBoxCol(string key, string title, string value, bool mustKeyIn)
        {
            return new XElement("col",
                new XAttribute("title", title ?? string.Empty),
                CreateInputBox(key, title, value, mustKeyIn));
        }

        // 文字輸入框
        private static XElement CreateInputBox(string key, string title, string value, bool mustKeyIn)
        {
            return new XElement("INPUTBOX",
                new XAttribute("key", key),
                new XAttribute("title", title ?? string.Empty),
                new XAttribute("qrymode", string.Empty),
                new XAttribute("mustkeyin", mustKeyIn ? "Y" : "N"), // 必填 Y／非必填 N
                value ?? string.Empty);
        }

        // 獨立 RADIOCHECK section（與 LIST 平級；選項用 checkitem／checkcode）
        private static XElement CreateRadioCheckPopup(
            string key,
            string title,
            IReadOnlyList<RadioOption> options,
            string selectedValue,
            bool mustKeyIn)
        {
            string normalizedSelected = selectedValue?.Trim() ?? string.Empty;
            XElement section = new XElement("section",
                new XAttribute("title", title ?? string.Empty),
                new XAttribute("type", "RADIOCHECK"),
                new XAttribute("showtype", "popup"),
                new XAttribute("key", key),
                new XAttribute("mustkeyin", mustKeyIn ? "Y" : "N")); // 必填 Y／非必填 N

            if (!string.IsNullOrWhiteSpace(normalizedSelected))
            {
                section.SetAttributeValue("default", normalizedSelected);
            }

            foreach (RadioOption optionItem in options ?? Array.Empty<RadioOption>())
            {
                if (optionItem == null || string.IsNullOrWhiteSpace(optionItem.Value))
                {
                    continue;
                }

                string label = string.IsNullOrWhiteSpace(optionItem.Label) ? optionItem.Value : optionItem.Label;
                section.Add(new XElement("checkitem",
                    new XAttribute("showtitle", label),
                    new XAttribute("checkcode", optionItem.Value)));
            }

            return section;
        }

        // 同車人數：沒有或超出範圍 → 0
        private static string FormatPassengers(decimal? passengers)
        {
            if (!passengers.HasValue)
            {
                return "0";
            }

            int value = (int)Math.Round(passengers.Value, MidpointRounding.AwayFromZero);
            if (value < 0 || value > 8)
            {
                return "0";
            }

            return value.ToString(CultureInfo.InvariantCulture);
        }

        // 路線代碼轉顯示名稱
        private static string ResolveBuslineLabel(IReadOnlyList<RadioOption> buslines, string buslineId)
        {
            if (string.IsNullOrWhiteSpace(buslineId))
            {
                return string.Empty;
            }

            RadioOption match = buslines?.FirstOrDefault(b =>
                string.Equals(b.Value, buslineId, StringComparison.OrdinalIgnoreCase));
            if (match != null && !string.IsNullOrWhiteSpace(match.Label))
            {
                return match.Label;
            }

            return buslineId;
        }

        private static string LocalizeOrKey(IStringLocalizer L, string key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return string.Empty;
            }

            string localized = L[key];
            if (string.IsNullOrWhiteSpace(localized))
            {
                return key;
            }

            return localized;
        }

        // 備註標題：（WIH／非 WIH 不同提示），括號加在欄位旁；標題／提示皆走多語系
        private static string BuildRemarksFieldTitle(bool isWih, IStringLocalizer L)
        {
            string label = LocalizeOrKey(L, "col.remark");
            string tipKey = isWih ? "summary-payment-tips-WIH" : "summary-payment-tips";
            string tip = L[tipKey];
            // 找不到語系資源時 IStringLocalizer 常回傳 key 本身，此時不加括號提示
            if (string.IsNullOrWhiteSpace(tip)
                || string.Equals(tip, tipKey, StringComparison.Ordinal))
            {
                return label;
            }

            return $"{label}（{tip}）";
        }

        // 掛賬部門：複雜分攤字串不直接顯示
        private static string FormatDeptIdForDisplay(string deptId)
        {
            if (string.IsNullOrWhiteSpace(deptId))
            {
                return string.Empty;
            }

            string trimmed = deptId.Trim();
            if (trimmed.StartsWith("[", StringComparison.Ordinal) || trimmed.StartsWith("{", StringComparison.Ordinal))
            {
                return string.Empty;
            }

            return trimmed;
        }

        // 展開各明細的分攤列
        private static List<ShareDeptRow> ExpandShareDeptRowsFromCashDetails(IReadOnlyList<CashDetailDto> details)
        {
            List<ShareDeptRow> result = new List<ShareDeptRow>();
            if (details == null)
            {
                return result;
            }

            foreach (CashDetailDto detail in details)
            {
                decimal fallbackAmount = detail.amount ?? 0m;
                // 優先用已解析的 deptList（與 web 相同）
                if (detail.deptList != null && detail.deptList.Count > 0)
                {
                    foreach (departCost dept in detail.deptList)
                    {
                        if (dept == null || string.IsNullOrWhiteSpace(dept.deptId))
                        {
                            continue;
                        }

                        result.Add(new ShareDeptRow
                        {
                            DeptId = dept.deptId,
                            Percent = dept.percent,
                            Amount = dept.amount != 0m ? dept.amount : fallbackAmount * dept.percent / 100m
                        });
                    }

                    continue;
                }

                foreach (ShareDeptRow row in ParseShareDeptJson(detail.deptid, fallbackAmount))
                {
                    result.Add(row);
                }
            }

            return result;
        }

        // 解析分攤（陣列／單筆／純字串）
        private static IEnumerable<ShareDeptRow> ParseShareDeptJson(string deptidJson, decimal fallbackAmount)
        {
            List<ShareDeptRow> rows = new List<ShareDeptRow>();
            if (string.IsNullOrWhiteSpace(deptidJson))
            {
                return rows;
            }

            string trimmed = deptidJson.Trim();
            try
            {
                if (trimmed.StartsWith("[", StringComparison.Ordinal))
                {
                    JArray array = JArray.Parse(trimmed);
                    foreach (JToken token in array)
                    {
                        ShareDeptRow row = MapShareToken(token, fallbackAmount);
                        if (row != null)
                        {
                            rows.Add(row);
                        }
                    }

                    return rows;
                }

                if (trimmed.StartsWith("{", StringComparison.Ordinal))
                {
                    JObject obj = JObject.Parse(trimmed);
                    ShareDeptRow row = MapShareToken(obj, fallbackAmount);
                    if (row != null)
                    {
                        rows.Add(row);
                    }

                    return rows;
                }
            }
            catch (JsonException)
            {
                // 解析失敗當一般部門代碼
            }

            rows.Add(new ShareDeptRow
            {
                DeptId = trimmed,
                Percent = 100m,
                Amount = fallbackAmount
            });
            return rows;
        }

        private static ShareDeptRow MapShareToken(JToken token, decimal fallbackAmount)
        {
            if (token == null || token.Type == JTokenType.Null)
            {
                return null;
            }

            string deptId = token.Value<string>("deptId")
                ?? token.Value<string>("deptid")
                ?? string.Empty;
            if (string.IsNullOrWhiteSpace(deptId))
            {
                return null;
            }

            decimal? percent = token.Value<decimal?>("percent");
            decimal? amount = token.Value<decimal?>("amount");

            return new ShareDeptRow
            {
                DeptId = deptId,
                Percent = percent ?? 100m,
                Amount = amount ?? fallbackAmount
            };
        }

        private sealed class ShareDeptRow
        {
            public string DeptId { get; set; }
            public decimal Percent { get; set; }
            public decimal Amount { get; set; }
        }
    }
}
