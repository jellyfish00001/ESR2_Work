using Analysis_Document.Models;
using Analysis_Document.Models.DataFormat;
using Analysis_Document.Respositories;

namespace Analysis_Document.Utilities
{
    public class DataFormatting
    {
        private readonly ILogger<DataFormatting> _logger;
        private readonly DataFormatDbHandle _dataFormatDbHandle;
        public DataFormatting(ILogger<DataFormatting> logger, DataFormatDbHandle dataFormatDbHandle)
        {
            _logger = logger;
            _dataFormatDbHandle = dataFormatDbHandle;
        }

/**
            * Apply data formatting rules to the extracted key-value pairs based on the model_id.
            * @param model_id The model ID to fetch formatting rules.
            * @param data The list of extracted key-value pairs.
            * @return A list of formatted key-value pairs.
            */
        public async Task<List<KeyValueFormatted>> DoDataFormatting(String model_id, List<KeyValue> data)
        {

            List<KeyValueFormatted> formattedData = new List<KeyValueFormatted>();
            DataFormattingBase dataFormattingBase = new DataFormattingBase
            {
                model_id = model_id
            };

            try
            {

                // Fetch data formatting rules from the database
                List<DataFormattingBase> dataFormattingBases = await _dataFormatDbHandle.GetDataFormattingBase(dataFormattingBase);
                if (dataFormattingBases == null || !dataFormattingBases.Any())
                {
                    _logger.LogInformation("No data formatting rules found for model_id: {ModelId}", model_id);
                    foreach (var item in data)
                    {
                        formattedData.Add(new KeyValueFormatted
                        {
                            key = item.key,
                            value = item.value,
                            confidence = item.confidence,
                            keyType = item.keyType,
                            newKey = item.key,
                            newValue = item.value
                        });
                    }

                    return formattedData;
                }
                else
                {
                    foreach (var item in data)
                    {
                        //找到item.key对应的DataFormattingBase，如果找不到则跳过
                        DataFormattingBase? dataFormat = dataFormattingBases.FirstOrDefault(df => df.source_keyname == item.key);
                        if (dataFormat == null)
                        {
                            _logger.LogInformation("No data formatting rule found for key: {Key}", item.key);
                            formattedData.Add(new KeyValueFormatted
                            {
                                key = item.key,
                                value = item.value,
                                confidence = item.confidence,
                                keyType = item.keyType,
                                newKey = item.key,
                                newValue = item.value,
                            });
                        }
                        else
                        {
                            var formattedKey = "";
                            var formattedValue = "";
                            if (dataFormat.rule_name == "Assign")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = dataFormat.target_format;
                            }
                            else if (dataFormat.rule_name == "Split")
                            {
                                if (int.TryParse(dataFormat.number_of_split, out int numberOfSplit) && numberOfSplit > 0)
                                {
                                    var splitValues = item.value?.Split(new[] { dataFormat.split_by! }, numberOfSplit, StringSplitOptions.None);
                                    if (splitValues != null && splitValues.Length > 0)
                                    {
                                        formattedKey = dataFormat.target_keyname;
                                        formattedValue = string.Join(dataFormat.split_by, splitValues);
                                    }
                                }
                            }
                            else if (dataFormat.rule_name == "Date")
                            {
                                if (DateTime.TryParse(item.value, out DateTime dateValue))
                                {
                                    formattedKey = dataFormat.target_keyname;
                                    formattedValue = dateValue.ToString(dataFormat.target_format);
                                }
                            }
                            else if (dataFormat.rule_name == "Preppend")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = dataFormat.target_format + item.value;
                            }
                            else if (dataFormat.rule_name == "Append")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = item.value + dataFormat.target_format;
                            }
                            else if (dataFormat.rule_name == "Replace")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = item.value?.Replace(dataFormat.source_format!, dataFormat.target_format!);
                            }
                            else if (dataFormat.rule_name == "Left")
                            {
                                if (int.TryParse(dataFormat.string_length, out int length) && length > 0)
                                {
                                    formattedKey = dataFormat.target_keyname;
                                    formattedValue = item.value?.Length > length ? item.value?.Substring(0, length) : item.value;
                                }
                            }
                            else if (dataFormat.rule_name == "Right")
                            {
                                if (int.TryParse(dataFormat.string_length, out int length) && length > 0)
                                {
                                    formattedKey = dataFormat.target_keyname;
                                    formattedValue = item.value?.Length > length ? item.value?.Substring(item.value.Length - length) : item.value;
                                }
                            }
                            else if (dataFormat.rule_name == "Empty")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = string.Empty;
                            }
                            else if (dataFormat.rule_name == "Multiplication")
                            {
                                if (double.TryParse(item.value, out double numberValue) && double.TryParse(dataFormat.target_format, out double multiplier))
                                {
                                    formattedKey = dataFormat.target_keyname;
                                    formattedValue = (numberValue * multiplier).ToString();
                                }
                            }
                            else if (dataFormat.rule_name == "Round")
                            {
                                if (double.TryParse(item.value, out double numberValue) && int.TryParse(dataFormat.string_length, out int decimalPlaces))
                                {
                                    formattedKey = dataFormat.target_keyname;
                                    formattedValue = Math.Round(numberValue, decimalPlaces).ToString();
                                }
                            }
                            else if (dataFormat.rule_name == "Uppercase")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = item.value?.ToUpperInvariant();
                            }
                            else if (dataFormat.rule_name == "Lowercase")
                            {
                                formattedKey = dataFormat.target_keyname;
                                formattedValue = item.value?.ToLowerInvariant();
                            }
                            else
                            {
                                formattedKey = item.key;
                                formattedValue = item.value;
                            }

                            formattedData.Add(new KeyValueFormatted
                            {
                                key = item.key,
                                value = item.value,
                                confidence = item.confidence,
                                keyType = item.keyType,
                                newKey = formattedKey,
                                newValue = formattedValue
                            });
                        }
                    }
                }
                return formattedData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in DoDataFormat for model_id: {ModelId}", model_id);
                throw new Exception("Error in DoDataFormat", ex);
            }
        }
    }
}