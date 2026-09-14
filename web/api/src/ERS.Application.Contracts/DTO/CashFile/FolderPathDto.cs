using System.Collections.Generic;

namespace ERS.Application.Contracts.DTO.CashFile
{
    public class FolderPathDto
    {
        public string baseFolder { get; set; }
        public Dictionary<string, string> mappings { get; set; }
    }
}