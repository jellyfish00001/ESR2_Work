using System.Collections.Generic;
using System.Xml;

namespace ERS.DTO.MobileSign
{
    // Uber 手機簽核：從回傳 XML 取出使用者填寫的欄位（只記錄，不存檔）
    public static class UberMobileEditableFieldsParser
    {
        public const string KeyProjectCode = "uber_projectcode";       // Project Code
        public const string KeyApplicationReason = "uber_applicationReason"; // 申請原因
        public const string KeyPassengers = "uber_passengers";         // 同車人數
        public const string KeyRemarks = "uber_remarks";               // 備註
        public const string KeyBusline = "uber_buslineid";             // 交通車路線

        // 取出各欄位；找不到的 key 放進 missingKeys（不擋簽核）
        public static Dictionary<string, string> TryParse(XmlDocument xmlDoc, out List<string> missingKeys)
        {
            missingKeys = new List<string>();
            Dictionary<string, string> values = new Dictionary<string, string>();
            TryAdd(values, xmlDoc, KeyProjectCode, missingKeys);
            TryAdd(values, xmlDoc, KeyApplicationReason, missingKeys);
            TryAdd(values, xmlDoc, KeyPassengers, missingKeys);
            TryAdd(values, xmlDoc, KeyRemarks, missingKeys);
            TryAdd(values, xmlDoc, KeyBusline, missingKeys);
            return values;
        }

        /// <summary>
        /// 只有下拉選單路徑，若是 INPUTBOXRESULT 須修正
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetRadioResult(XmlDocument doc, string key)
        {
            return doc
                .SelectSingleNode($"//FORMDATA/RADIORESULT/RESULT[@key='{key}']")
                ?.InnerText;
        }

        // 有值就寫入；沒有就記 missing
        private static void TryAdd(
            Dictionary<string, string> values,
            XmlDocument xmlDoc,
            string key,
            List<string> missingKeys)
        {
            string value = TryGetValueByKey(xmlDoc, key);
            if (string.IsNullOrWhiteSpace(value))
            {
                missingKeys.Add(key);
                return;
            }

            values[key] = value;
        }

        // 依 key 找節點（多種路徑試一次）
        private static string TryGetValueByKey(XmlDocument xmlDoc, string key)
        {
            if (xmlDoc == null || string.IsNullOrWhiteSpace(key))
            {
                return null;
            }

            string[] xpaths =
            {
                $"//*[@key='{key}']",
                $"//RESULT[@key='{key}']",
                $"//RESULTTAG[@key='{key}']",
                $"//INPUTBOX[@key='{key}']",
                $"//section[@key='{key}']"
            };

            foreach (string xpath in xpaths)
            {
                XmlNode node = xmlDoc.SelectSingleNode(xpath);
                if (node == null)
                {
                    continue;
                }

                string value = ExtractNodeValue(node);
                if (!string.IsNullOrWhiteSpace(value))
                {
                    return value.Trim();
                }
            }

            return null;
        }

        // 取值順序：value／default／checkcode 屬性 → 已勾選項目 → 文字內容
        private static string ExtractNodeValue(XmlNode node)
        {
            if (node.Attributes?["value"] != null
                && !string.IsNullOrWhiteSpace(node.Attributes["value"].Value))
            {
                return node.Attributes["value"].Value;
            }

            if (node.Attributes?["default"] != null
                && !string.IsNullOrWhiteSpace(node.Attributes["default"].Value))
            {
                return node.Attributes["default"].Value;
            }

            if (node.Attributes?["checkcode"] != null
                && !string.IsNullOrWhiteSpace(node.Attributes["checkcode"].Value))
            {
                return node.Attributes["checkcode"].Value;
            }

            // 下拉已選項目（相容 option／checkitem）
            XmlNode selected = node.SelectSingleNode(
                ".//*[@selected='Y' or @checked='Y' or @check='Y']");
            if (selected != null)
            {
                if (selected.Attributes?["value"] != null
                    && !string.IsNullOrWhiteSpace(selected.Attributes["value"].Value))
                {
                    return selected.Attributes["value"].Value;
                }

                if (selected.Attributes?["checkcode"] != null
                    && !string.IsNullOrWhiteSpace(selected.Attributes["checkcode"].Value))
                {
                    return selected.Attributes["checkcode"].Value;
                }

                if (!string.IsNullOrWhiteSpace(selected.InnerText))
                {
                    return selected.InnerText;
                }
            }

            // RADIOCHECK 回傳可能只帶 key + 選中的 checkitem
            XmlNode checkItem = node.SelectSingleNode("./checkitem[@checkcode]");
            if (checkItem?.Attributes?["checkcode"] != null
                && !string.IsNullOrWhiteSpace(checkItem.Attributes["checkcode"].Value)
                && node.ChildNodes.Count == 1)
            {
                return checkItem.Attributes["checkcode"].Value;
            }

            return node.InnerText;
        }
    }
}
