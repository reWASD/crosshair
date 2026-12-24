using System;
using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace DiscSoft.NET.Base.Utils
{
    public static class DSUtils
    {
        private const int OpenAttempts = 50;
        private const int OpenRetryDelayMs = 100;

        /// <summary>Lets all users of the computer read and change the file.</summary>
        public static void GrantAccess(string path)
        {
            try
            {
                var file = new FileInfo(path);
                var security = file.GetAccessControl();
                var users = new SecurityIdentifier(WellKnownSidType.AuthenticatedUserSid, null);
                security.SetAccessRule(new FileSystemAccessRule(users, FileSystemRights.FullControl, AccessControlType.Allow));
                file.SetAccessControl(security);
            }
            catch (Exception e)
            {
                Tracer.TraceException(e);
            }
        }

        /// <summary>Opens a file and waits while another process holds it. Returns null if the file is missing or stays busy.</summary>
        public static FileStream WaitForFile(string path, FileMode mode, FileAccess access, FileShare share)
        {
            for (var attempt = 0; attempt < OpenAttempts; attempt++)
            {
                try
                {
                    return new FileStream(path, mode, access, share);
                }
                catch (FileNotFoundException)
                {
                    return null;
                }
                catch (IOException)
                {
                    Thread.Sleep(OpenRetryDelayMs);
                }
            }

            return null;
        }
    }
}
