using System.Collections.Generic;

namespace ERS.DTO
{
     public class EnvironmentSettings
     {
         public string IDM { get; set; }
         public string WiShare { get; set; }
         public string ERS { get; set; }
         public string ClientSecret { get; set; }
     }
    
     public class GlobalConfig
     {
         public EnvironmentSettings QAS { get; set; } // 測試環境
         public EnvironmentSettings PRD { get; set; } // 正式環境
         public List<string> Companys { get; set; } // 公司別
    }
}
