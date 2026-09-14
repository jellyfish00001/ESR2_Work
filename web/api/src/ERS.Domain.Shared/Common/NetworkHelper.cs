using System;
using System.IO;
using System.Runtime.InteropServices;

namespace ERS.Domain.Shared.Common
{
    public class NetworkHelper
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct NETRESOURCE
        {
            public int dwScope;
            public int dwType;
            public int dwDisplayType;
            public int dwUsage;
            public string lpLocalName;
            public string lpRemoteName;
            public string lpComment;
            public string lpProvider;
        }

        [DllImport("mpr.dll")]
        private static extern int WNetAddConnection2(ref NETRESOURCE lpNetResource, string password, string username, int flags);

        [DllImport("mpr.dll")]
        private static extern int WNetCancelConnection2(string lpName, uint flags, bool force);

        /// <summary> 建立連線至共享資料夾 </summary>
        public int ConnectToSharedFolder(string networkPath, string username, string password)
        {
            NETRESOURCE netResource = new NETRESOURCE
            {
                dwType = 1, // Disk
                lpRemoteName = networkPath,
                lpLocalName = null,
                lpProvider = null
            };

            int result = WNetAddConnection2(ref netResource, password, username, 0);
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to connect to network path. Win32Error: {result}");
            }
            return result;
        }

        /// <summary> 中斷共享資料夾連線 </summary>
        public int DisconnectFromSharedFolder(string networkPath)
        {
            int result = WNetCancelConnection2(networkPath, 0, true);
            if (result != 0)
            {
                throw new InvalidOperationException($"Failed to disconnect from network path. Win32Error: {result}");
            }
            return result;
        }

        /// <summary> 確認目錄是否存在，若無則創建 </summary>
        public void EnsureDirectoryExists(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }
    }

    public class FolderPathDto
    {
        public string ADaccount { get; set; }
        public string ADpassword { get; set; }
        public string baseFolder { get; set; }
        public System.Collections.Generic.Dictionary<string, string> mappings { get; set; }
    }
}
