namespace Analysis_Document.Models
{
    public class KeyValue
    {
        public string? key { get; set; }
        public string? value { get; set; }
        public double? confidence { get; set; }
        public string? keyType { get; set; }
    }

    public class KeyValueFormatted : KeyValue
    {
        public string? newKey { get; set; }
        public string? newValue { get; set; }
    }
}