using FileManager.Helpers;
using FileManager.Models;

namespace FileManager.Services;

public class FileService
{
    // بترجع الفولدرات والملفات اللي جوه مسار معين
    public List<FileItem> GetItems(string path)
    {
        List<FileItem> result = new List<FileItem>();

        DirectoryInfo folder = new DirectoryInfo(path);
        if (!folder.Exists)
        {
            throw new DirectoryNotFoundException("Folder not found: " + path);
        }

        // 1) الفولدرات الأول
        foreach (DirectoryInfo dir in folder.GetDirectories())
        {
            // نتخطى المخفي
            if ((dir.Attributes & FileAttributes.Hidden) != 0) continue;

            FileItem item = new FileItem();
            item.Name = dir.Name;
            item.FullPath = dir.FullName;
            item.IsDirectory = true;
            item.Type = FileHelper.GetTypeName(dir.FullName, true);
            item.Created = dir.CreationTime;
            item.Modified = dir.LastWriteTime;
            result.Add(item);
        }

        // 2) بعدها الملفات
        foreach (FileInfo file in folder.GetFiles())
        {
            if ((file.Attributes & FileAttributes.Hidden) != 0) continue;

            FileItem item = new FileItem();
            item.Name = file.Name;
            item.FullPath = file.FullName;
            item.IsDirectory = false;
            item.Size = file.Length;
            item.Type = FileHelper.GetTypeName(file.FullName, false);
            item.Created = file.CreationTime;
            item.Modified = file.LastWriteTime;
            result.Add(item);
        }

        return result;
    }

    // بتجيب الدرايفات كأنها فولدرات
    public List<FileItem> GetDrives()
    {
        List<FileItem> result = new List<FileItem>();

        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady) continue;   // نتخطى الدرايف الفاضي

            FileItem item = new FileItem();
            item.Name = drive.Name;
            item.FullPath = drive.Name;
            item.IsDirectory = true;
            item.IsDrive = true;
            item.Size = drive.TotalSize;
            item.Type = "Drive";
            result.Add(item);
        }

        return result;
    }
    // بتتأكد إن الاسم مفيهوش رموز ممنوعة
    public void CheckName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be empty.");

        if (name.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
            throw new ArgumentException("Name contains invalid characters.");
    }

    public string CreateFile(string folder, string name)
    {
        CheckName(name);
        string path = Path.Combine(folder, name);

        if (File.Exists(path) || Directory.Exists(path))
            throw new IOException("\"" + name + "\" already exists.");

        File.Create(path).Close();
        return path;
    }

    public string CreateFolder(string folder, string name)
    {
        CheckName(name);
        string path = Path.Combine(folder, name);

        if (File.Exists(path) || Directory.Exists(path))
            throw new IOException("\"" + name + "\" already exists.");

        Directory.CreateDirectory(path);
        return path;
    }

    public void Delete(string path)
    {
        if (Directory.Exists(path))
            Directory.Delete(path, true);
        else if (File.Exists(path))
            File.Delete(path);
        else
            throw new FileNotFoundException("The item no longer exists.");
    }

    // ---------- نسخ ونقل (بنسبة تقدم) ----------

    // بتنسخ ملف أو فولدر لفولدر الوجهة، وبترجع المسار الجديد
    public string Copy(string source, string destFolder, Action<int> report)
    {
        bool isFolder = Directory.Exists(source);
        string target = MakeUniquePath(Path.Combine(destFolder, Path.GetFileName(source)), isFolder);

        if (isFolder && target.StartsWith(source + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Cannot copy a folder into itself.");

        long total = isFolder ? GetFolderSize(source) : new FileInfo(source).Length;
        long done = 0;

        if (isFolder)
            CopyFolder(source, target, total, ref done, report);
        else
            CopyOneFile(source, target, total, ref done, report);

        report(100);
        return target;
    }

    // بتنقل: على نفس الدرايف بتغيّر المكان، وبين درايفين بتنسخ وتمسح الأصل
    public string Move(string source, string destFolder, Action<int> report)
    {
        bool isFolder = Directory.Exists(source);
        string target = MakeUniquePath(Path.Combine(destFolder, Path.GetFileName(source)), isFolder);

        if (isFolder && target.StartsWith(source + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
            throw new IOException("Cannot move a folder into itself.");

        string? sourceRoot = Path.GetPathRoot(source);
        string? targetRoot = Path.GetPathRoot(target);

        if (string.Equals(sourceRoot, targetRoot, StringComparison.OrdinalIgnoreCase))
        {
            if (isFolder) Directory.Move(source, target);
            else File.Move(source, target);
            report(100);
        }
        else
        {
            Copy(source, destFolder, report);
            Delete(source);
        }
        return target;
    }

    // لو الاسم موجود في الوجهة بنضيف (2) و(3)...
    private string MakeUniquePath(string path, bool isFolder)
    {
        if (!File.Exists(path) && !Directory.Exists(path)) return path;

        string dir = Path.GetDirectoryName(path)!;
        string name = isFolder ? Path.GetFileName(path) : Path.GetFileNameWithoutExtension(path);
        string ext = isFolder ? "" : Path.GetExtension(path);

        int i = 2;
        string candidate = Path.Combine(dir, name + " (" + i + ")" + ext);
        while (File.Exists(candidate) || Directory.Exists(candidate))
        {
            i = i + 1;
            candidate = Path.Combine(dir, name + " (" + i + ")" + ext);
        }
        return candidate;
    }

    private long GetFolderSize(string folder)
    {
        EnumerationOptions options = new EnumerationOptions();
        options.RecurseSubdirectories = true;
        options.IgnoreInaccessible = true;

        long total = 0;
        foreach (string file in Directory.GetFiles(folder, "*", options))
        {
            total = total + new FileInfo(file).Length;
        }
        return total;
    }

    private void CopyOneFile(string src, string dst, long total, ref long done, Action<int> report)
    {
        FileStream input = new FileStream(src, FileMode.Open, FileAccess.Read, FileShare.Read);
        FileStream output = new FileStream(dst, FileMode.CreateNew, FileAccess.Write);

        try
        {
            byte[] buffer = new byte[81920];
            int read = input.Read(buffer, 0, buffer.Length);

            while (read > 0)
            {
                output.Write(buffer, 0, read);
                done = done + read;

                if (total > 0)
                    report((int)(done * 100 / total));

                read = input.Read(buffer, 0, buffer.Length);
            }
        }
        finally
        {
            input.Close();
            output.Close();
        }
    }

    private void CopyFolder(string src, string dst, long total, ref long done, Action<int> report)
    {
        Directory.CreateDirectory(dst);

        foreach (string file in Directory.GetFiles(src))
        {
            CopyOneFile(file, Path.Combine(dst, Path.GetFileName(file)), total, ref done, report);
        }

        foreach (string dir in Directory.GetDirectories(src))
        {
            CopyFolder(dir, Path.Combine(dst, Path.GetFileName(dir)), total, ref done, report);
        }
    }

    // ---------- قراءة وكتابة ----------
    public string ReadText(string path)
    {
        FileInfo info = new FileInfo(path);
        if (!info.Exists)
            throw new FileNotFoundException("File not found.");

        if (info.Length > 2 * 1024 * 1024)
            throw new IOException("File is too large to show (limit is 2 MB).");

        return File.ReadAllText(path);
    }

    public void WriteText(string path, string text)
    {
        File.WriteAllText(path, text);
    }
    public List<DriveData> GetDriveData()
    {
        List<DriveData> list = new List<DriveData>();

        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            if (!drive.IsReady) continue;    

            DriveData data = new DriveData();
            data.Name = drive.Name;
            data.Label = drive.VolumeLabel;
            data.Total = drive.TotalSize;
            data.Free = drive.AvailableFreeSpace;

            if (drive.DriveType == DriveType.Fixed) data.TypeName = "Local Disk";
            else if (drive.DriveType == DriveType.Removable) data.TypeName = "Removable Disk";
            else if (drive.DriveType == DriveType.Network) data.TypeName = "Network Drive";
            else data.TypeName = drive.DriveType.ToString();

            list.Add(data);
        }

        return list;
    }
}