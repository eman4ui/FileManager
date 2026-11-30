using FileManager.Helpers;
using FileManager.Models;
using FileManager.Services;
using System.IO;
using FileManager.Information;

namespace FileManager
{
    public partial class MainForm : Form
    {
        private readonly SemaphoreSlim _fileLock = new SemaphoreSlim(1, 1);
        private const string DrivesMarker = "::drives";
        private readonly LogService _log = new LogService();
        private readonly OperationManager _ops = new OperationManager();
        private readonly FileService _files = new FileService();
        private string _currentPath = "";
        private readonly Stack<string> _history = new Stack<string>();
        public MainForm()
        {
            InitializeComponent();
            SetupTopBar();
            SetupGrid();
            SetupServices();
            SetupSidebar();
            LoadDrives();
        }
        // ================= Toolbar =================
        private bool InRealFolder()
        {
            if (_currentPath == "" || _currentPath == DrivesMarker)
            {
                MessageBox.Show("Open a folder first.", "File Manager");
                return false;
            }
            return true;
        }

        private FileItem? RequireSelection()
        {
            FileItem? item = GetSelectedItem();
            if (item == null)
                MessageBox.Show("Select a file or folder first.", "File Manager");
            return item;
        }

        private void RefreshCurrentFolder()
        {
            if (_currentPath != "" && _currentPath != DrivesMarker)
                OpenFolder(_currentPath, lblPageTitle.Text, false);
            LoadDrives();
        }

        private void NewFile()
        {
            if (!InRealFolder()) return;

            string? name = InputDialog.Show("New File", "File name:", "New File.txt");
            if (name == null) return;

            try
            {
                string path = _files.CreateFile(_currentPath, name);
                _log.Log("Created file: " + path, LogLevel.Success);
                RefreshCurrentFolder();
            }
            catch (Exception ex)
            {
                _log.Log("Create file failed: " + ex.Message, LogLevel.Error);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NewFolder()
        {
            if (!InRealFolder()) return;

            string? name = InputDialog.Show("New Folder", "Folder name:", "New Folder");
            if (name == null) return;

            try
            {
                string path = _files.CreateFolder(_currentPath, name);
                _log.Log("Created folder: " + path, LogLevel.Success);
                RefreshCurrentFolder();
            }
            catch (Exception ex)
            {
                _log.Log("Create folder failed: " + ex.Message, LogLevel.Error);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteSelected()
        {
            FileItem? item = RequireSelection();
            if (item == null) return;

            if (item.IsDrive)
            {
                MessageBox.Show("Drives cannot be deleted.", "File Manager");
                return;
            }

            DialogResult answer = MessageBox.Show(
                "Delete \"" + item.Name + "\" permanently?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            string path = item.FullPath;

            RunInBackground("Delete: " + item.Name,
                report =>
                {
                    _files.Delete(path);
                },
                RefreshCurrentFolder);
        }

        // move = true يعني نقل، false يعني نسخ
        private void CopyOrMove(bool move)
        {
            string verb = "Copy";
            if (move) verb = "Move";

            FileItem? item = RequireSelection();
            if (item == null) return;

            if (item.IsDrive)
            {
                MessageBox.Show("A whole drive cannot be copied or moved.", "File Manager");
                return;
            }

            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "Choose destination folder";

            if (dialog.ShowDialog() != DialogResult.OK) return;

            // ناخد نسخة من القيم قبل ما الـ Thread تبدأ
            string source = item.FullPath;
            string destination = dialog.SelectedPath;

            RunInBackground(verb + ": " + item.Name,
                report =>
                {
                    if (move)
                    {
                        _files.Move(source, destination, report);
                    }
                    else
                    {
                        _files.Copy(source, destination, report);
                    }
                },
                RefreshCurrentFolder);
        }

        // editable = false يعني Read، true يعني Write
        private void ReadOrWrite(bool editable)
        {
            FileItem? item = RequireSelection();
            if (item == null) return;

            if (item.IsDirectory)
            {
                MessageBox.Show("Select a file, not a folder.", "File Manager");
                return;
            }

            string path = item.FullPath;
            string fileName = item.Name;
            string text = "";

            string title = "Read: " + fileName;
            if (editable) title = "Load: " + fileName;

            RunInBackground(title,
                report => { text = _files.ReadText(path); },
                () =>
                {
                    TextEditorForm editor = new TextEditorForm(fileName, text, !editable);
                    DialogResult result = editor.ShowDialog(this);

                    if (editable && result == DialogResult.OK)
                        SaveText(path, fileName, editor.Content);

                    editor.Dispose();
                });
        }

        private void SaveText(string path, string fileName, string content)
        {
            RunInBackground("Write: " + fileName,
                report => { _files.WriteText(path, content); },
                RefreshCurrentFolder);
        }
        // بتشغّل أي شغل في Thread خلفية، وبتحدّث حالة العملية والنسبة واللوج
        private void RunInBackground(string name, Action<Action<int>> work, Action? onSuccess)
        {
            int id = _ops.Create(name);                    // تظهر بحالة Waiting
            _log.Log(name + " - queued", LogLevel.Info);

            Thread worker = new Thread(() =>
            {
                _fileLock.Wait();                          // لو في عملية شغالة نستنى هنا
                try
                {
                    _ops.Start(id);                        // Running
                    _log.Log(name + " - started", LogLevel.Info);

                    work(percent => _ops.Report(id, percent));

                    _ops.Complete(id);                     // Completed
                    _log.Log(name + " - completed", LogLevel.Success);

                    if (onSuccess != null) RunOnUi(onSuccess);
                }
                catch (Exception ex)
                {
                    _ops.Fail(id, ex.Message);             // Failed
                    _log.Log(name + " - failed: " + ex.Message, LogLevel.Error);
                    RunOnUi(() => MessageBox.Show(ex.Message, name,
                        MessageBoxButtons.OK, MessageBoxIcon.Error));
                }
                finally
                {
                    _fileLock.Release();                   // لازم نرجّع المفتاح مهما حصل
                }
            });

            worker.IsBackground = true;
            worker.Start();
        }

        private void StartSearch()
        {
            string term = txtSearch.Text.Trim();

            // خانة فاضية: ارجع للفولدر العادي
            if (term == "")
            {
                if (_currentPath != "" && _currentPath != DrivesMarker)
                    OpenFolder(_currentPath, lblPageTitle.Text, false);
                return;
            }

            if (!InRealFolder()) return;

            string folder = _currentPath;
            string pattern = "*" + term + "*";

            int id = _ops.Create("Search: " + term);
            _log.Log("Search started: " + term, LogLevel.Info);

            // البحث مش بيغيّر حاجة، فمش بيستنى الـ Semaphore
            Thread worker = new Thread(() =>
            {
                try
                {
                    _ops.Start(id);

                    SearchResult result = SearchManager.SearchFiles(folder, pattern);
                    if (!result.Success) throw new Exception(result.ErrorMessage);

                    List<FileItem> items = new List<FileItem>();
                    foreach (string path in result.Files)
                    {
                        FileInfo file = new FileInfo(path);
                        if (!file.Exists) continue;        // ممكن يكون اتمسح أثناء البحث

                        FileItem item = new FileItem();
                        item.Name = file.Name;
                        item.FullPath = file.FullName;
                        item.IsDirectory = false;
                        item.Size = file.Length;
                        item.Type = FileHelper.GetTypeName(file.FullName, false);
                        item.Created = file.CreationTime;
                        item.Modified = file.LastWriteTime;
                        items.Add(item);
                    }

                    _ops.Complete(id);
                    _log.Log("Search finished: " + items.Count + " result(s)", LogLevel.Success);

                    RunOnUi(() =>
                    {
                        FillGrid(items);
                        lblPageTitle.Text = "Search: " + term;
                    });
                }
                catch (Exception ex)
                {
                    _ops.Fail(id, ex.Message);
                    _log.Log("Search failed: " + ex.Message, LogLevel.Error);
                }
            });

            worker.IsBackground = true;
            worker.Start();
        }

        private void ShowSelectedFileDetails()
        {
            FileItem? item = GetSelectedItem();

            if (item == null)
                return;

            try
            {
                if (item.IsDrive)
                {
                    // درايف
                    label9.Text = item.Name;
                    label7.Text = "Drive";
                    label10.Text = FileHelper.FormatSize(item.Size);
                    label8.Text = "-";
                    label11.Text = "-";
                }
                else if (item.IsDirectory)
                {
                    // فولدر
                    DirectoryInfo folder = new DirectoryInfo(item.FullPath);

                    label9.Text = folder.Name;
                    label7.Text = "Folder";
                    label8.Text = folder.CreationTime.ToString();
                    label11.Text = folder.LastWriteTime.ToString();

                    // عدد الحاجات اللي جوه الفولدر
                    label10.Text = "-";
                    label10.Text = folder.GetFileSystemInfos().Length + " items";
                }
                else
                {
                    // ملف
                    FileInfo file = FileInformation.GetFileInfo(item.FullPath);

                    double sizeInKB = file.Length / 1024.0;

                    label9.Text = file.Name;
                    label7.Text = file.Extension;
                    label10.Text = sizeInKB.ToString("F2") + " KB";
                    label8.Text = file.CreationTime.ToString();
                    label11.Text = file.LastWriteTime.ToString();
                }
            }
            catch (Exception ex)
            {
                _log.Log("Cannot read details: " + ex.Message, LogLevel.Error);
            }
        }

        private void DgvFiles_SelectionChanged(object? sender, EventArgs e)
        {
            ShowSelectedFileDetails();
        }
        // ================= Drives =================
        private void LoadDrives()
        {
            // نقرا الدرايفات في Thread عشان الدرايفات البعيدة ممكن تتأخر
            Thread worker = new Thread(() =>
            {
                List<DriveData> drives = _files.GetDriveData();
                RunOnUi(() => BuildDriveCards(drives));
            });
            worker.IsBackground = true;
            worker.Start();
        }

        private void BuildDriveCards(List<DriveData> drives)
        {
            // نمسح الكروت القديمة
            flpDrives.Controls.Clear();
            flpDrives.FlowDirection = FlowDirection.TopDown;
            flpDrives.WrapContents = false;
            flpDrives.AutoScroll = true;

            int width = flpDrives.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 6;

            foreach (DriveData drive in drives)
            {
                DriveCard card = new DriveCard(drive, width);
                string driveName = drive.Name;

                // الضغط على الكارت يفتح الدرايف
                card.Click += (s, e) => OpenFolder(driveName, driveName);

                flpDrives.Controls.Add(card);
            }
        }

        // ================= Sidebar =================
        private void SetupSidebar()
        {
            string userFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            btnHome.Click += (s, e) => OpenFolder(userFolder, "Home");
            btnDocuments.Click += (s, e) => OpenFolder(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Documents");
            btnPictures.Click += (s, e) => OpenFolder(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Pictures");
            btnDownloads.Click += (s, e) => OpenFolder(
                Path.Combine(userFolder, "Downloads"), "Downloads");

            btnThisPC.Click += (s, e) => ShowDrives("This PC");
            btnDrives.Click += (s, e) => ShowDrives("Drives");


            btnBack.Click += (s, e) => GoBack();
            btnUp.Click += (s, e) => GoUp();

            // الجدول
            dgvFiles.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenSelected();
            };
            btnNewFile.Click += (s, e) => NewFile();
            btnNewFolder.Click += (s, e) => NewFolder();
            btnDelete.Click += (s, e) => DeleteSelected();
            btnOpen.Click += (s, e) => OpenSelected();
            btnCopy.Click += (s, e) => CopyOrMove(false);
            btnMove.Click += (s, e) => CopyOrMove(true);
            btnRead.Click += (s, e) => ReadOrWrite(false);
            btnWrite.Click += (s, e) => ReadOrWrite(true);

            OpenFolder(userFolder, "Home");
        }
        private void OpenFolder(string path, string title, bool saveHistory = true)
        {
            try
            {
                List<FileItem> items = _files.GetItems(path);

                if (saveHistory && _currentPath != "" && _currentPath != path)
                {
                    _history.Push(_currentPath);
                }

                _currentPath = path;
                txtPath.Text = path;
                lblPageTitle.Text = title;
                FillGrid(items);

                _log.Log("Opened: " + path + " (" + items.Count + " items)", LogLevel.Info);
            }
            catch (Exception ex)
            {
                _log.Log("Cannot open " + path + ": " + ex.Message, LogLevel.Error);
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // ================= التنقل =================

        private void GoBack()
        {
            if (_history.Count == 0) return;

            string previous = _history.Pop();

            if (previous == DrivesMarker)
                ShowDrives("This PC", false);
            else
                OpenFolder(previous, GetFolderName(previous), false);
        }
        private void GoUp()
        {
            if (_currentPath == "" || _currentPath == DrivesMarker) return;

            DirectoryInfo? parent = Directory.GetParent(_currentPath);

            if (parent == null)
            {
                ShowDrives("This PC");
            }
            else
            {
                OpenFolder(parent.FullName, GetFolderName(parent.FullName));
            }
        }
        private FileItem? GetSelectedItem()
        {
            if (dgvFiles.SelectedRows.Count == 0) return null;
            return dgvFiles.SelectedRows[0].Tag as FileItem;
        }
        private void OpenSelected()
        {
            FileItem? item = RequireSelection();
            if (item == null) return;

            if (item.IsDirectory)
            {
                OpenFolder(item.FullPath, item.Name);
            }
            else
            {
                try
                {

                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo(item.FullPath) { UseShellExecute = true });
                    _log.Log("Opened file: " + item.FullPath, LogLevel.Info);
                }
                catch (Exception ex)
                {
                    _log.Log("Cannot open file: " + ex.Message, LogLevel.Error);
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private string GetFolderName(string path)
        {
            string name = Path.GetFileName(path.TrimEnd('\\'));

            if (name == "")
                return path;

            return name;
        }

        private void ShowDrives(string title, bool saveHistory = true)
        {
            try
            {
                List<FileItem> items = _files.GetDrives();

                if (saveHistory && _currentPath != "" && _currentPath != DrivesMarker)
                {
                    _history.Push(_currentPath);
                }

                _currentPath = DrivesMarker;
                txtPath.Text = title;
                lblPageTitle.Text = title;
                FillGrid(items);

                _log.Log("Showing drives (" + items.Count + ")", LogLevel.Info);
            }
            catch (Exception ex)
            {
                _log.Log("Cannot read drives: " + ex.Message, LogLevel.Error);
            }
        }
        private void FillGrid(List<FileItem> items)
        {
            dgvFiles.Rows.Clear();

            foreach (FileItem item in items)
            {
                // أيقونة الفولدر أو الملف
                string icon = "📄  ";
                if (item.IsDirectory) icon = "📁  ";

                // الفولدر العادي ملوش حجم
                string size = "";
                if (!item.IsDirectory || item.IsDrive) size = FileHelper.FormatSize(item.Size);

                string date = "";
                if (item.Modified != default(DateTime)) date = item.Modified.ToString("yyyy-MM-dd HH:mm");

                int index = dgvFiles.Rows.Add(icon + item.Name, item.Type, size, date);
                dgvFiles.Rows[index].Tag = item;
            }
        }
        private void SetupServices()
        {
            _log.MessageLogged += entry => RunOnUi(() => AppendLog(entry));
            _log.Cleared += () => RunOnUi(() => txtLog.Clear());
            _ops.Changed += () => RunOnUi(RefreshOperationsUi);

            btnClearLog.Click += (s, e) => _log.Clear();

            _log.Log("Application started", LogLevel.Info);
            RefreshOperationsUi();
        }

        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;

            if (InvokeRequired)
                BeginInvoke(action);
            else
                action();
        }

        private void AppendLog(LogEntry entry)
        {
            // لون الرسالة حسب نوعها
            Color color = Color.FromArgb(55, 65, 81);

            if (entry.Level == LogLevel.Success) color = Color.FromArgb(22, 163, 74);
            if (entry.Level == LogLevel.Warning) color = Color.FromArgb(217, 119, 6);
            if (entry.Level == LogLevel.Error) color = Color.FromArgb(220, 38, 38);

            txtLog.SelectionStart = txtLog.TextLength;
            txtLog.SelectionLength = 0;
            txtLog.SelectionColor = color;
            string time = entry.Time.ToString("HH:mm:ss");
            txtLog.AppendText("[" + time + "] " + entry.Level + ": " + entry.Message + Environment.NewLine);
            txtLog.ScrollToCaret();
        }

        private void RefreshOperationsUi()
        {
            lblRunning.Text = "Running: " + _ops.CountByStatus(OperationStatus.Running);
            lblWaiting.Text = "Waiting: " + _ops.CountByStatus(OperationStatus.Waiting);
            lblCompleted.Text = "Completed: " + _ops.CountByStatus(OperationStatus.Completed);
            lblFailed.Text = "Failed: " + _ops.CountByStatus(OperationStatus.Failed);
            lblTotal.Text = "Total: " + _ops.TotalCount();

            List<OperationInfo> list = _ops.GetCopy();

            lvOperations.Items.Clear();
            foreach (OperationInfo op in list)
            {
                ListViewItem item = new ListViewItem(op.Name);
                item.SubItems.Add(op.Status.ToString());
                item.SubItems.Add(op.Progress + "%");
                lvOperations.Items.Add(item);
            }

            OperationInfo? running = null;
            foreach (OperationInfo op in list)
            {
                if (op.Status == OperationStatus.Running)
                {
                    running = op;
                    break;
                }
            }

            if (running != null)
            {
                pbOperation.Value = running.Progress;
                lblPercent.Text = running.Progress + "%";
                lblStatus.Text = "Status: " + running.Name;
            }
            else
            {
                pbOperation.Value = 0;
                lblPercent.Text = "0%";
                lblStatus.Text = "Status: Idle";
            }
        }
        private void SetupTopBar()
        {
            btnRefresh.Click += BtnRefresh_Click;
            btnSearch.Click += BtnSearch_Click;
            txtSearch.KeyDown += TxtSearch_KeyDown;
        }

        private void SetupGrid()
        {

            dgvFiles.ColumnHeadersDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#1B1F3B");
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.ReadOnly = true;
            dgvFiles.RowHeadersVisible = false;
            dgvFiles.MultiSelect = false;
            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.BorderStyle = BorderStyle.None;
            dgvFiles.BackgroundColor = Color.White;
            dgvFiles.GridColor = ColorTranslator.FromHtml("#E5E7EB");
            dgvFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvFiles.EnableHeadersVisualStyles = false;
            dgvFiles.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#1B1F3B");
            dgvFiles.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFiles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvFiles.ColumnHeadersHeight = 38;
            dgvFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvFiles.RowTemplate.Height = 34;
            dgvFiles.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvFiles.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#374151");
            dgvFiles.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#EDE9FE");
            dgvFiles.DefaultCellStyle.SelectionForeColor = ColorTranslator.FromHtml("#4C1D95");
            dgvFiles.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F9FAFB");
            dgvFiles.SelectionChanged += DgvFiles_SelectionChanged;
        }

        // تحديث الفولدر مع Progress تجريبي عشان تظهر حالة Running و Waiting
        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            RunInBackground("Refresh",
                report =>
                {
                    for (int i = 1; i <= 100; i++)
                    {
                        Thread.Sleep(30);
                        report(i);
                    }
                },
                RefreshCurrentFolder);
        }
        private void BtnSearch_Click(object? sender, EventArgs e)
        {
            StartSearch();
        }

        private void TxtSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                BtnSearch_Click(sender, EventArgs.Empty);
            }
        }

        private void btnHome_Enter(object sender, EventArgs e)
        {
            btnHome.BackColor = Color.Indigo;
        }

        private void btnThisPC_Enter(object sender, EventArgs e)
        {
            btnThisPC.BackColor = Color.Indigo;
        }

        private void btnDocuments_Enter(object sender, EventArgs e)
        {
            btnDocuments.BackColor = Color.Indigo;
        }

        private void btnPictures_Enter(object sender, EventArgs e)
        {
            btnPictures.BackColor = Color.Indigo;
        }

        private void btnDownloads_Enter(object sender, EventArgs e)
        {
            btnDownloads.BackColor = Color.Indigo;

        }
        private void btnDrives_Enter(object sender, EventArgs e)
        {
            btnDrives.BackColor = Color.Indigo;

        }
        private void btnSettings_Enter(object sender, EventArgs e)
        {

        }
        private void btnDrives_Leave(object sender, EventArgs e)
        {
            btnDrives.BackColor = Color.FromArgb(27, 31, 59);
        }

        private void btnHome_Leave(object sender, EventArgs e)
        {
            btnHome.BackColor = Color.FromArgb(27, 31, 59);
        }

        private void btnThisPC_Leave(object sender, EventArgs e)
        {
            btnThisPC.BackColor = Color.FromArgb(27, 31, 59);

        }

        private void btnDocuments_Leave(object sender, EventArgs e)
        {
            btnDocuments.BackColor = Color.FromArgb(27, 31, 59);

        }

        private void btnPictures_Leave(object sender, EventArgs e)
        {
            btnPictures.BackColor = Color.FromArgb(27, 31, 59);

        }

        private void btnDownloads_Leave(object sender, EventArgs e)
        {
            btnDownloads.BackColor = Color.FromArgb(27, 31, 59);

        }

        private void btnSettings_Leave(object sender, EventArgs e)
        {

        }
        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void txtPath_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlToolbar_Paint(object sender, PaintEventArgs e)
        {

        }
        private void pnlOpsHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
