namespace Analysis_Document.Utilities
{
    public class UserNameRestore
    {
        public static string RestoreUserName(string userName)
        {
            if (string.IsNullOrEmpty(userName))
            {
                return string.Empty;
            }

            // Replace underscores with spaces
            return userName.Replace('_', ' ');
        }
        //存儲方法和獲取方法
        public static string GetUserName(string userName)
        {
            return RestoreUserName(userName);
        }

        public static void SetUserName(string userName)
        {
            // This method can be used to set the user name if needed
            // Currently, it just calls RestoreUserName for consistency
            RestoreUserName(userName);
        }
        
    }
}