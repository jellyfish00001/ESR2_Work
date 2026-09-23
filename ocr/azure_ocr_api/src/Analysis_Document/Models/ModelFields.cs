namespace Analysis_Document.Models
{
    public class ModelFields
    {
        public string? api_version { get; set; }
        public string? com_model_id { get; set; }
        public string? com_model_name { get; set; }
        public string? model_id { get; set; }
        public string? model_name { get; set; }
        public List<ModelFieldsItems>? model_fields { get; set; }
    }

    public class ModelFieldsItems
    {
        public string? column_name { get; set; } 
        public string? column_type { get; set; }
    }

    public class ModelFieldsTable
    {
        public string? api_version { get; set; }
        public string? com_model_id { get; set; }
        public string? com_model_name { get; set; }
        public string? model_id { get; set; }
        public string? model_name { get; set; }
        public string? column_name { get; set; } 
        public string? column_type { get; set; }
    }
    public class ModelFieldsItemArray
    {
         public string? api_version { get; set; }
        public string? model_id { get; set; }
        public string? model_name { get; set; }
        public string? column_name { get; set; }
         public List<ModelFieldsItemArrayList>? column_array { get; set; }
        
    }
    public class ModelFieldsItemArrayList
    {
        public string? column_name { get; set; } 
        public string? column_type { get; set; }
        
    }
    public class ModelFieldsItemTable
    {
         public string? api_version { get; set; }
        public string? model_id { get; set; }
        public string? model_name { get; set; }
        public string? column_name { get; set; }
        public string? column_type { get; set; }
        
    }
}