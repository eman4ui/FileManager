using System;
using System.Collections.Generic;
using System.Text;

namespace FileManager.Helpers;

public static class FileHelper
{
    public static string FormatSize(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB", "TB" };
        double size = bytes;
        int i = 0;
        while (size >= 1024 && i < units.Length - 1)
        {
            size /= 1024;
            i++;
        }
        return i == 0 ? $"{bytes} B" : $"{size:0.##} {units[i]}";
    }

    public static string GetTypeName(string path, bool isDirectory)
    {
        if (isDirectory) return "Folder";

        string ext = Path.GetExtension(path).TrimStart('.').ToUpper();
        return ext == "" ? "File" : $"{ext} File";
    }
}