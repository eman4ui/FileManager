namespace FileManager.Models;

public class DriveData
{
    public string Name { get; set; } = "";       // مثلاً C:\
    public string Label { get; set; } = "";      // اسم الدرايف
    public string TypeName { get; set; } = "";   // Local Disk
    public long Total { get; set; }              // المساحة الكلية
    public long Free { get; set; }               // المساحة الفاضية

    // المساحة المستخدمة = الكلية - الفاضية
    public long Used
    {
        get { return Total - Free; }
    }
}