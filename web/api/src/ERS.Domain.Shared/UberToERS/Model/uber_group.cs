namespace ERS.UberToERS.Model
{
    public class uber_group
    {
        public string seq { get; set; } //群組編號
        public string group_name { get; set; } //群組名稱
        public string sftp { get; set; } //SFTP帳號
        public string company { get; set; }
        public string site { get; set; }
        public string enable { get; set; } //是否啟用
    }
}