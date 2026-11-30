using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace FileManager.Information
{
    public class FileInformation
    {
        public static FileInfo GetFileInfo(string filePath)
        {
            return new FileInfo(filePath);
        }
        public static string GetDriveInformation(string driveName)
        {
            try
            {
                DriveInfo drive = new DriveInfo(driveName);
                if (!drive.IsReady)
                {
                    return "Drive is not ready";
                }
                return "Name :: " + drive.Name +
                       "\nType :: " + drive.DriveType +
                       "\nAvailable Free Space :: " + drive.AvailableFreeSpace +
                       "\nTotal Space :: " + drive.TotalSize +
                       "\nDrive Format :: " + drive.DriveFormat;
            }
            catch (Exception ex)
            {
                return "Error :: " + ex.Message;
            }
        }
    }

}