using System;
using System.Collections.Generic;
using System.Text;

namespace FileManager.Models;

public class FileItem
{
    public string Name { get; set; } = "";
    public string FullPath { get; set; } = "";
    public bool IsDirectory { get; set; }
    public long Size { get; set; }
    public DateTime Created { get; set; }
    public DateTime Modified { get; set; }
    public string Type { get; set; } = "";
    public bool IsDrive { get; set; }
}
