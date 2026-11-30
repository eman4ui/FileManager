namespace FileManager
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnDrives = new Button();
            btnDownloads = new Button();
            btnPictures = new Button();
            btnDocuments = new Button();
            btnThisPC = new Button();
            btnHome = new Button();
            pnlLogo = new Panel();
            lblLogo = new Label();
            pnlTopBar = new Panel();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            lblPageTitle = new Label();
            pnlTopLine = new Panel();
            pnlPathBar = new Panel();
            btnBack = new Button();
            btnUp = new Button();
            txtPath = new TextBox();
            dgvFiles = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colSize = new DataGridViewTextBoxColumn();
            colModified = new DataGridViewTextBoxColumn();
            pnlToolbar = new Panel();
            btnRead = new Button();
            btnWrite = new Button();
            btnMove = new Button();
            btnNewFolder = new Button();
            btnOpen = new Button();
            btnCopy = new Button();
            btnDelete = new Button();
            btnNewFile = new Button();
            pnlMain = new Panel();
            pnlRight = new Panel();
            pnlDrives = new Panel();
            flpDrives = new FlowLayoutPanel();
            pnlDetails = new Panel();
            label11 = new Label();
            label7 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            pnlOps = new Panel();
            txtLog = new RichTextBox();
            lvOperations = new ListView();
            Coperation = new ColumnHeader();
            Cstatus = new ColumnHeader();
            Cprogress = new ColumnHeader();
            pnlProgress = new Panel();
            lblPercent = new Label();
            lblStatus = new Label();
            pbOperation = new ProgressBar();
            pnlOpsHeader = new Panel();
            btnClearLog = new Button();
            lblWaiting = new Label();
            lblCompleted = new Label();
            lblOpsTitle = new Label();
            lblFailed = new Label();
            lblRunning = new Label();
            lblTotal = new Label();
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            pnlTopBar.SuspendLayout();
            pnlPathBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).BeginInit();
            pnlToolbar.SuspendLayout();
            pnlMain.SuspendLayout();
            pnlRight.SuspendLayout();
            pnlDrives.SuspendLayout();
            pnlDetails.SuspendLayout();
            pnlOps.SuspendLayout();
            pnlProgress.SuspendLayout();
            pnlOpsHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(27, 31, 59);
            pnlSidebar.Controls.Add(btnDrives);
            pnlSidebar.Controls.Add(btnDownloads);
            pnlSidebar.Controls.Add(btnPictures);
            pnlSidebar.Controls.Add(btnDocuments);
            pnlSidebar.Controls.Add(btnThisPC);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(240, 713);
            pnlSidebar.TabIndex = 0;
            // 
            // btnDrives
            // 
            btnDrives.Cursor = Cursors.Hand;
            btnDrives.Dock = DockStyle.Top;
            btnDrives.FlatAppearance.BorderSize = 0;
            btnDrives.FlatStyle = FlatStyle.Flat;
            btnDrives.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDrives.ForeColor = Color.White;
            btnDrives.Location = new Point(0, 330);
            btnDrives.Name = "btnDrives";
            btnDrives.Padding = new Padding(20, 0, 0, 0);
            btnDrives.Size = new Size(240, 48);
            btnDrives.TabIndex = 6;
            btnDrives.Text = "💾   Drives";
            btnDrives.TextAlign = ContentAlignment.BottomLeft;
            btnDrives.UseVisualStyleBackColor = true;
            btnDrives.Enter += btnDrives_Enter;
            btnDrives.Leave += btnDrives_Leave;
            // 
            // btnDownloads
            // 
            btnDownloads.Cursor = Cursors.Hand;
            btnDownloads.Dock = DockStyle.Top;
            btnDownloads.FlatAppearance.BorderSize = 0;
            btnDownloads.FlatStyle = FlatStyle.Flat;
            btnDownloads.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDownloads.ForeColor = Color.White;
            btnDownloads.Location = new Point(0, 282);
            btnDownloads.Name = "btnDownloads";
            btnDownloads.Padding = new Padding(20, 0, 0, 0);
            btnDownloads.Size = new Size(240, 48);
            btnDownloads.TabIndex = 5;
            btnDownloads.Text = "⬇️   Downloads";
            btnDownloads.TextAlign = ContentAlignment.BottomLeft;
            btnDownloads.UseVisualStyleBackColor = true;
            btnDownloads.Enter += btnDownloads_Enter;
            btnDownloads.Leave += btnDownloads_Leave;
            // 
            // btnPictures
            // 
            btnPictures.Cursor = Cursors.Hand;
            btnPictures.Dock = DockStyle.Top;
            btnPictures.FlatAppearance.BorderSize = 0;
            btnPictures.FlatStyle = FlatStyle.Flat;
            btnPictures.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPictures.ForeColor = Color.White;
            btnPictures.Location = new Point(0, 234);
            btnPictures.Name = "btnPictures";
            btnPictures.Padding = new Padding(20, 0, 0, 0);
            btnPictures.Size = new Size(240, 48);
            btnPictures.TabIndex = 4;
            btnPictures.Text = "🖼️   Pictures";
            btnPictures.TextAlign = ContentAlignment.BottomLeft;
            btnPictures.UseVisualStyleBackColor = true;
            btnPictures.Enter += btnPictures_Enter;
            btnPictures.Leave += btnPictures_Leave;
            // 
            // btnDocuments
            // 
            btnDocuments.Cursor = Cursors.Hand;
            btnDocuments.Dock = DockStyle.Top;
            btnDocuments.FlatAppearance.BorderSize = 0;
            btnDocuments.FlatStyle = FlatStyle.Flat;
            btnDocuments.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDocuments.ForeColor = Color.White;
            btnDocuments.Location = new Point(0, 186);
            btnDocuments.Name = "btnDocuments";
            btnDocuments.Padding = new Padding(20, 0, 0, 0);
            btnDocuments.Size = new Size(240, 48);
            btnDocuments.TabIndex = 3;
            btnDocuments.Text = "📄   Documents";
            btnDocuments.TextAlign = ContentAlignment.BottomLeft;
            btnDocuments.UseVisualStyleBackColor = true;
            btnDocuments.Enter += btnDocuments_Enter;
            btnDocuments.Leave += btnDocuments_Leave;
            // 
            // btnThisPC
            // 
            btnThisPC.Cursor = Cursors.Hand;
            btnThisPC.Dock = DockStyle.Top;
            btnThisPC.FlatAppearance.BorderSize = 0;
            btnThisPC.FlatStyle = FlatStyle.Flat;
            btnThisPC.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnThisPC.ForeColor = Color.White;
            btnThisPC.Location = new Point(0, 138);
            btnThisPC.Name = "btnThisPC";
            btnThisPC.Padding = new Padding(20, 0, 0, 0);
            btnThisPC.Size = new Size(240, 48);
            btnThisPC.TabIndex = 2;
            btnThisPC.Text = "💻   This PC";
            btnThisPC.TextAlign = ContentAlignment.BottomLeft;
            btnThisPC.UseVisualStyleBackColor = true;
            btnThisPC.Enter += btnThisPC_Enter;
            btnThisPC.Leave += btnThisPC_Leave;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(27, 31, 59);
            btnHome.Cursor = Cursors.Hand;
            btnHome.Dock = DockStyle.Top;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(0, 90);
            btnHome.Name = "btnHome";
            btnHome.Padding = new Padding(20, 0, 0, 0);
            btnHome.Size = new Size(240, 48);
            btnHome.TabIndex = 1;
            btnHome.Text = "🏠   Home";
            btnHome.TextAlign = ContentAlignment.BottomLeft;
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Enter += btnHome_Enter;
            btnHome.Leave += btnHome_Leave;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(240, 90);
            pnlLogo.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Dock = DockStyle.Fill;
            lblLogo.Font = new Font("Segoe UI Symbol", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(240, 90);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "📁  File Manager";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlTopBar
            // 
            pnlTopBar.BackColor = Color.White;
            pnlTopBar.Controls.Add(btnSearch);
            pnlTopBar.Controls.Add(txtSearch);
            pnlTopBar.Controls.Add(btnRefresh);
            pnlTopBar.Controls.Add(lblPageTitle);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(1022, 70);
            pnlTopBar.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.DarkSlateGray;
            btnSearch.Location = new Point(847, 24);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(42, 30);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "🔍";
            btnSearch.UseVisualStyleBackColor = true;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.Location = new Point(566, 22);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search files...";
            txtSearch.Size = new Size(280, 32);
            txtSearch.TabIndex = 3;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.FromArgb(124, 58, 237);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(891, 18);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 38);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI Black", 22F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(55, 65, 81);
            lblPageTitle.Location = new Point(15, 16);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(131, 50);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Home";
            // 
            // pnlTopLine
            // 
            pnlTopLine.BackColor = Color.FromArgb(229, 231, 235);
            pnlTopLine.Dock = DockStyle.Top;
            pnlTopLine.Location = new Point(0, 70);
            pnlTopLine.Name = "pnlTopLine";
            pnlTopLine.Size = new Size(1022, 1);
            pnlTopLine.TabIndex = 1;
            // 
            // pnlPathBar
            // 
            pnlPathBar.Controls.Add(btnBack);
            pnlPathBar.Controls.Add(btnUp);
            pnlPathBar.Controls.Add(txtPath);
            pnlPathBar.Dock = DockStyle.Top;
            pnlPathBar.Location = new Point(0, 127);
            pnlPathBar.Name = "pnlPathBar";
            pnlPathBar.Padding = new Padding(15, 4, 15, 4);
            pnlPathBar.Size = new Size(1022, 42);
            pnlPathBar.TabIndex = 12;
            // 
            // btnBack
            // 
            btnBack.Cursor = Cursors.Hand;
            btnBack.Dock = DockStyle.Left;
            btnBack.Location = new Point(57, 4);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(42, 34);
            btnBack.TabIndex = 2;
            btnBack.Text = "⬅";
            btnBack.UseVisualStyleBackColor = false;
            // 
            // btnUp
            // 
            btnUp.Cursor = Cursors.Hand;
            btnUp.Dock = DockStyle.Left;
            btnUp.Location = new Point(15, 4);
            btnUp.Name = "btnUp";
            btnUp.Size = new Size(42, 34);
            btnUp.TabIndex = 1;
            btnUp.Text = "⬆";
            btnUp.UseVisualStyleBackColor = false;
            // 
            // txtPath
            // 
            txtPath.BorderStyle = BorderStyle.FixedSingle;
            txtPath.Dock = DockStyle.Right;
            txtPath.Font = new Font("Segoe UI", 11F);
            txtPath.Location = new Point(174, 4);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(833, 32);
            txtPath.TabIndex = 0;
            txtPath.TextChanged += txtPath_TextChanged;
            // 
            // dgvFiles
            // 
            dgvFiles.AllowUserToAddRows = false;
            dgvFiles.AllowUserToDeleteRows = false;
            dgvFiles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFiles.BackgroundColor = Color.White;
            dgvFiles.BorderStyle = BorderStyle.None;
            dgvFiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFiles.Columns.AddRange(new DataGridViewColumn[] { colName, colType, colSize, colModified });
            dgvFiles.Dock = DockStyle.Fill;
            dgvFiles.GridColor = Color.FromArgb(229, 231, 235);
            dgvFiles.Location = new Point(0, 169);
            dgvFiles.MultiSelect = false;
            dgvFiles.Name = "dgvFiles";
            dgvFiles.RowHeadersVisible = false;
            dgvFiles.RowHeadersWidth = 51;
            dgvFiles.RowTemplate.ReadOnly = true;
            dgvFiles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFiles.Size = new Size(732, 344);
            dgvFiles.TabIndex = 13;
            // 
            // colName
            // 
            colName.FillWeight = 45F;
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            // 
            // colType
            // 
            colType.FillWeight = 15F;
            colType.HeaderText = "Type";
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            // 
            // colSize
            // 
            colSize.FillWeight = 15F;
            colSize.HeaderText = "Size";
            colSize.MinimumWidth = 6;
            colSize.Name = "colSize";
            // 
            // colModified
            // 
            colModified.FillWeight = 25F;
            colModified.HeaderText = "Date Modified";
            colModified.MinimumWidth = 6;
            colModified.Name = "colModified";
            // 
            // pnlToolbar
            // 
            pnlToolbar.Controls.Add(btnRead);
            pnlToolbar.Controls.Add(btnWrite);
            pnlToolbar.Controls.Add(btnMove);
            pnlToolbar.Controls.Add(btnNewFolder);
            pnlToolbar.Controls.Add(btnOpen);
            pnlToolbar.Controls.Add(btnCopy);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(btnNewFile);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 71);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1022, 56);
            pnlToolbar.TabIndex = 14;
            pnlToolbar.Paint += pnlToolbar_Paint;
            // 
            // btnRead
            // 
            btnRead.BackColor = Color.White;
            btnRead.Cursor = Cursors.Hand;
            btnRead.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRead.FlatStyle = FlatStyle.Flat;
            btnRead.Font = new Font("Segoe UI", 10F);
            btnRead.ForeColor = Color.FromArgb(55, 65, 81);
            btnRead.Location = new Point(610, -2);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(135, 58);
            btnRead.TabIndex = 20;
            btnRead.Text = "📖 Read";
            btnRead.UseVisualStyleBackColor = false;
            // 
            // btnWrite
            // 
            btnWrite.BackColor = Color.White;
            btnWrite.Cursor = Cursors.Hand;
            btnWrite.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnWrite.FlatStyle = FlatStyle.Flat;
            btnWrite.Font = new Font("Segoe UI", 10F);
            btnWrite.ForeColor = Color.FromArgb(55, 65, 81);
            btnWrite.Location = new Point(741, -2);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(143, 58);
            btnWrite.TabIndex = 19;
            btnWrite.Text = "💾 Write";
            btnWrite.UseVisualStyleBackColor = false;
            // 
            // btnMove
            // 
            btnMove.BackColor = Color.White;
            btnMove.Cursor = Cursors.Hand;
            btnMove.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnMove.FlatStyle = FlatStyle.Flat;
            btnMove.Font = new Font("Segoe UI", 10F);
            btnMove.ForeColor = Color.FromArgb(55, 65, 81);
            btnMove.Location = new Point(368, -1);
            btnMove.Name = "btnMove";
            btnMove.Size = new Size(116, 58);
            btnMove.TabIndex = 18;
            btnMove.Text = "✂️ Move";
            btnMove.UseVisualStyleBackColor = false;
            // 
            // btnNewFolder
            // 
            btnNewFolder.BackColor = Color.White;
            btnNewFolder.Cursor = Cursors.Hand;
            btnNewFolder.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnNewFolder.FlatStyle = FlatStyle.Flat;
            btnNewFolder.Font = new Font("Segoe UI", 10F);
            btnNewFolder.ForeColor = Color.FromArgb(55, 65, 81);
            btnNewFolder.Location = new Point(120, -1);
            btnNewFolder.Name = "btnNewFolder";
            btnNewFolder.Size = new Size(136, 58);
            btnNewFolder.TabIndex = 16;
            btnNewFolder.Text = "📁 New Folder";
            btnNewFolder.UseVisualStyleBackColor = false;
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.White;
            btnOpen.Cursor = Cursors.Hand;
            btnOpen.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Font = new Font("Segoe UI", 10F);
            btnOpen.ForeColor = Color.FromArgb(55, 65, 81);
            btnOpen.Location = new Point(878, -2);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(144, 58);
            btnOpen.TabIndex = 14;
            btnOpen.Text = "📂 Open";
            btnOpen.UseVisualStyleBackColor = false;
            // 
            // btnCopy
            // 
            btnCopy.BackColor = Color.White;
            btnCopy.Cursor = Cursors.Hand;
            btnCopy.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCopy.FlatStyle = FlatStyle.Flat;
            btnCopy.Font = new Font("Segoe UI", 10F);
            btnCopy.ForeColor = Color.FromArgb(55, 65, 81);
            btnCopy.Location = new Point(254, -1);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(115, 58);
            btnCopy.TabIndex = 15;
            btnCopy.Text = "📋 Copy";
            btnCopy.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.White;
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.ForeColor = Color.FromArgb(55, 65, 81);
            btnDelete.Location = new Point(483, -2);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(128, 58);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "🗑️ Delete";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnNewFile
            // 
            btnNewFile.BackColor = Color.White;
            btnNewFile.Cursor = Cursors.Hand;
            btnNewFile.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnNewFile.FlatStyle = FlatStyle.Flat;
            btnNewFile.Font = new Font("Segoe UI", 10F);
            btnNewFile.ForeColor = Color.FromArgb(55, 65, 81);
            btnNewFile.Location = new Point(1, -1);
            btnNewFile.Name = "btnNewFile";
            btnNewFile.Size = new Size(122, 58);
            btnNewFile.TabIndex = 12;
            btnNewFile.Text = "📄 New File";
            btnNewFile.UseVisualStyleBackColor = false;
            // 
            // pnlMain
            // 
            pnlMain.BackColor = Color.FromArgb(243, 244, 246);
            pnlMain.Controls.Add(dgvFiles);
            pnlMain.Controls.Add(pnlRight);
            pnlMain.Controls.Add(pnlOps);
            pnlMain.Controls.Add(pnlPathBar);
            pnlMain.Controls.Add(pnlToolbar);
            pnlMain.Controls.Add(pnlTopLine);
            pnlMain.Controls.Add(pnlTopBar);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(240, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1022, 713);
            pnlMain.TabIndex = 8;
            // 
            // pnlRight
            // 
            pnlRight.Controls.Add(pnlDrives);
            pnlRight.Controls.Add(pnlDetails);
            pnlRight.Dock = DockStyle.Right;
            pnlRight.Location = new Point(732, 169);
            pnlRight.Name = "pnlRight";
            pnlRight.Padding = new Padding(10, 10, 0, 10);
            pnlRight.Size = new Size(290, 344);
            pnlRight.TabIndex = 15;
            // 
            // pnlDrives
            // 
            pnlDrives.Controls.Add(flpDrives);
            pnlDrives.Dock = DockStyle.Fill;
            pnlDrives.Location = new Point(10, 245);
            pnlDrives.Name = "pnlDrives";
            pnlDrives.Size = new Size(280, 89);
            pnlDrives.TabIndex = 11;
            // 
            // flpDrives
            // 
            flpDrives.AutoSize = true;
            flpDrives.Dock = DockStyle.Fill;
            flpDrives.FlowDirection = FlowDirection.TopDown;
            flpDrives.Font = new Font("Segoe UI", 10F);
            flpDrives.Location = new Point(0, 0);
            flpDrives.Name = "flpDrives";
            flpDrives.Size = new Size(280, 89);
            flpDrives.TabIndex = 1;
            flpDrives.WrapContents = false;
            // 
            // pnlDetails
            // 
            pnlDetails.BackColor = Color.White;
            pnlDetails.Controls.Add(label11);
            pnlDetails.Controls.Add(label7);
            pnlDetails.Controls.Add(label10);
            pnlDetails.Controls.Add(label9);
            pnlDetails.Controls.Add(label8);
            pnlDetails.Controls.Add(label6);
            pnlDetails.Controls.Add(label5);
            pnlDetails.Controls.Add(label4);
            pnlDetails.Controls.Add(label3);
            pnlDetails.Controls.Add(label2);
            pnlDetails.Controls.Add(label1);
            pnlDetails.Dock = DockStyle.Top;
            pnlDetails.Location = new Point(10, 10);
            pnlDetails.Name = "pnlDetails";
            pnlDetails.Size = new Size(280, 235);
            pnlDetails.TabIndex = 0;
            // 
            // label11
            // 
            label11.AutoEllipsis = true;
            label11.Font = new Font("Segoe UI", 10F);
            label11.ForeColor = Color.FromArgb(55, 65, 81);
            label11.Location = new Point(15, 212);
            label11.Name = "label11";
            label11.Size = new Size(255, 20);
            label11.TabIndex = 10;
            label11.Text = "-";
            // 
            // label7
            // 
            label7.AutoEllipsis = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.ForeColor = Color.FromArgb(55, 65, 81);
            label7.Location = new Point(15, 88);
            label7.Name = "label7";
            label7.Size = new Size(255, 20);
            label7.TabIndex = 6;
            label7.Text = "-";
            // 
            // label10
            // 
            label10.AutoEllipsis = true;
            label10.Font = new Font("Segoe UI", 10F);
            label10.ForeColor = Color.FromArgb(55, 65, 81);
            label10.Location = new Point(15, 129);
            label10.Name = "label10";
            label10.Size = new Size(255, 20);
            label10.TabIndex = 9;
            label10.Text = "-";
            // 
            // label9
            // 
            label9.AutoEllipsis = true;
            label9.Font = new Font("Segoe UI", 10F);
            label9.ForeColor = Color.FromArgb(55, 65, 81);
            label9.Location = new Point(15, 44);
            label9.Name = "label9";
            label9.Size = new Size(255, 20);
            label9.TabIndex = 8;
            label9.Text = "-";
            // 
            // label8
            // 
            label8.AutoEllipsis = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.ForeColor = Color.FromArgb(55, 65, 81);
            label8.Location = new Point(15, 171);
            label8.Name = "label8";
            label8.Size = new Size(255, 20);
            label8.TabIndex = 7;
            label8.Text = "-";
            // 
            // label6
            // 
            label6.ForeColor = Color.FromArgb(107, 114, 128);
            label6.Location = new Point(18, 69);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 5;
            label6.Text = "Type";
            // 
            // label5
            // 
            label5.ForeColor = Color.FromArgb(107, 114, 128);
            label5.Location = new Point(18, 111);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 4;
            label5.Text = "Size";
            // 
            // label4
            // 
            label4.ForeColor = Color.FromArgb(107, 114, 128);
            label4.Location = new Point(18, 194);
            label4.Name = "label4";
            label4.Size = new Size(75, 20);
            label4.TabIndex = 3;
            label4.Text = "Modified";
            // 
            // label3
            // 
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(18, 152);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 2;
            label3.Text = "Created";
            // 
            // label2
            // 
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(18, 26);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 1;
            label2.Text = "Name";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, -3);
            label1.Name = "label1";
            label1.Size = new Size(91, 25);
            label1.TabIndex = 0;
            label1.Text = "Details";
            // 
            // pnlOps
            // 
            pnlOps.BackColor = Color.White;
            pnlOps.Controls.Add(txtLog);
            pnlOps.Controls.Add(lvOperations);
            pnlOps.Controls.Add(pnlProgress);
            pnlOps.Controls.Add(pnlOpsHeader);
            pnlOps.Dock = DockStyle.Bottom;
            pnlOps.Location = new Point(0, 513);
            pnlOps.Name = "pnlOps";
            pnlOps.Size = new Size(1022, 200);
            pnlOps.TabIndex = 16;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.FromArgb(249, 250, 251);
            txtLog.BorderStyle = BorderStyle.None;
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLog.Location = new Point(369, 44);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(653, 112);
            txtLog.TabIndex = 10;
            txtLog.Text = "";
            // 
            // lvOperations
            // 
            lvOperations.BorderStyle = BorderStyle.None;
            lvOperations.Columns.AddRange(new ColumnHeader[] { Coperation, Cstatus, Cprogress });
            lvOperations.Dock = DockStyle.Left;
            lvOperations.FullRowSelect = true;
            lvOperations.Location = new Point(0, 44);
            lvOperations.Name = "lvOperations";
            lvOperations.Size = new Size(369, 112);
            lvOperations.TabIndex = 10;
            lvOperations.UseCompatibleStateImageBehavior = false;
            lvOperations.View = View.Details;
            // 
            // Coperation
            // 
            Coperation.Text = "Operation";
            Coperation.Width = 170;
            // 
            // Cstatus
            // 
            Cstatus.Text = "Status";
            Cstatus.Width = 90;
            // 
            // Cprogress
            // 
            Cprogress.Text = "Progress";
            Cprogress.Width = 80;
            // 
            // pnlProgress
            // 
            pnlProgress.BackColor = Color.FromArgb(249, 250, 251);
            pnlProgress.Controls.Add(lblPercent);
            pnlProgress.Controls.Add(lblStatus);
            pnlProgress.Controls.Add(pbOperation);
            pnlProgress.Dock = DockStyle.Bottom;
            pnlProgress.Location = new Point(0, 156);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new Size(1022, 44);
            pnlProgress.TabIndex = 6;
            // 
            // lblPercent
            // 
            lblPercent.AutoSize = true;
            lblPercent.Font = new Font("Segoe UI", 10F);
            lblPercent.Location = new Point(655, 12);
            lblPercent.Name = "lblPercent";
            lblPercent.Size = new Size(33, 23);
            lblPercent.TabIndex = 9;
            lblPercent.Text = "0%";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 10F);
            lblStatus.Location = new Point(15, 12);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(220, 22);
            lblStatus.TabIndex = 7;
            lblStatus.Text = "Status: Idle";
            // 
            // pbOperation
            // 
            pbOperation.Location = new Point(245, 11);
            pbOperation.Name = "pbOperation";
            pbOperation.Size = new Size(400, 22);
            pbOperation.TabIndex = 8;
            // 
            // pnlOpsHeader
            // 
            pnlOpsHeader.Controls.Add(btnClearLog);
            pnlOpsHeader.Controls.Add(lblWaiting);
            pnlOpsHeader.Controls.Add(lblCompleted);
            pnlOpsHeader.Controls.Add(lblOpsTitle);
            pnlOpsHeader.Controls.Add(lblFailed);
            pnlOpsHeader.Controls.Add(lblRunning);
            pnlOpsHeader.Controls.Add(lblTotal);
            pnlOpsHeader.Dock = DockStyle.Top;
            pnlOpsHeader.Location = new Point(0, 0);
            pnlOpsHeader.Name = "pnlOpsHeader";
            pnlOpsHeader.Size = new Size(1022, 44);
            pnlOpsHeader.TabIndex = 0;
            pnlOpsHeader.Paint += pnlOpsHeader_Paint;
            // 
            // btnClearLog
            // 
            btnClearLog.BackColor = Color.FromArgb(124, 58, 237);
            btnClearLog.Cursor = Cursors.Hand;
            btnClearLog.FlatStyle = FlatStyle.Flat;
            btnClearLog.ForeColor = Color.White;
            btnClearLog.Location = new Point(715, 10);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new Size(234, 30);
            btnClearLog.TabIndex = 6;
            btnClearLog.Text = "\U0001f9f9 Clear Logs";
            btnClearLog.UseVisualStyleBackColor = false;
            // 
            // lblWaiting
            // 
            lblWaiting.AutoSize = true;
            lblWaiting.Font = new Font("Segoe UI", 10F);
            lblWaiting.Location = new Point(330, 14);
            lblWaiting.Name = "lblWaiting";
            lblWaiting.Size = new Size(86, 23);
            lblWaiting.TabIndex = 5;
            lblWaiting.Text = "Waiting: 0";
            // 
            // lblCompleted
            // 
            lblCompleted.AutoSize = true;
            lblCompleted.Font = new Font("Segoe UI", 10F);
            lblCompleted.Location = new Point(430, 14);
            lblCompleted.Name = "lblCompleted";
            lblCompleted.Size = new Size(112, 23);
            lblCompleted.TabIndex = 4;
            lblCompleted.Text = "Completed: 0";
            // 
            // lblOpsTitle
            // 
            lblOpsTitle.AutoSize = true;
            lblOpsTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOpsTitle.Location = new Point(15, 10);
            lblOpsTitle.Name = "lblOpsTitle";
            lblOpsTitle.Size = new Size(184, 28);
            lblOpsTitle.TabIndex = 0;
            lblOpsTitle.Text = "Operations Center";
            // 
            // lblFailed
            // 
            lblFailed.AutoSize = true;
            lblFailed.Font = new Font("Segoe UI", 10F);
            lblFailed.Location = new Point(550, 14);
            lblFailed.Name = "lblFailed";
            lblFailed.Size = new Size(71, 23);
            lblFailed.TabIndex = 3;
            lblFailed.Text = "Failed: 0";
            // 
            // lblRunning
            // 
            lblRunning.AutoSize = true;
            lblRunning.Font = new Font("Segoe UI", 10F);
            lblRunning.Location = new Point(230, 13);
            lblRunning.Name = "lblRunning";
            lblRunning.Size = new Size(92, 23);
            lblRunning.TabIndex = 1;
            lblRunning.Text = "Running: 0";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 10F);
            lblTotal.Location = new Point(640, 14);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(64, 23);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total: 0";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1262, 713);
            Controls.Add(pnlMain);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimumSize = new Size(1100, 650);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "File Manager";
            pnlSidebar.ResumeLayout(false);
            pnlLogo.ResumeLayout(false);
            pnlTopBar.ResumeLayout(false);
            pnlTopBar.PerformLayout();
            pnlPathBar.ResumeLayout(false);
            pnlPathBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFiles).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlMain.ResumeLayout(false);
            pnlRight.ResumeLayout(false);
            pnlDrives.ResumeLayout(false);
            pnlDrives.PerformLayout();
            pnlDetails.ResumeLayout(false);
            pnlOps.ResumeLayout(false);
            pnlProgress.ResumeLayout(false);
            pnlProgress.PerformLayout();
            pnlOpsHeader.ResumeLayout(false);
            pnlOpsHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSidebar;
        private Panel pnlLogo;
        private Label lblLogo;
        private Button btnDrives;
        private Button btnDownloads;
        private Button btnPictures;
        private Button btnDocuments;
        private Button btnThisPC;
        private Button btnHome;
        private Panel pnlTopBar;
        private Button btnSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Label lblPageTitle;
        private Panel pnlTopLine;
        private Panel pnlPathBar;
        private Button btnBack;
        private Button btnUp;
        private TextBox txtPath;
        private DataGridView dgvFiles;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colSize;
        private DataGridViewTextBoxColumn colModified;
        private Panel pnlToolbar;
        private Panel pnlMain;
        private Button btnMove;
        private Button btnRename;
        private Button btnNewFolder;
        private Button btnOpen;
        private Button btnCopy;
        private Button btnDelete;
        private Button btnNewFile;
        private Button btnWrite;
        private Button btnRead;
        private Panel pnlRight;
        private Panel pnlDetails;
        private Label label2;
        private Label label1;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label7;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Panel pnlDrives;
        private Panel pnlOps;
        private FlowLayoutPanel flpDrives;
        private Panel pnlOpsHeader;
        private Label lblWaiting;
        private Label lblCompleted;
        private Label lblFailed;
        private Label lblTotal;
        private Label lblRunning;
        private Label lblOpsTitle;
        private Button btnClearLog;
        private Panel pnlProgress;
        private Label lblStatus;
        private ProgressBar pbOperation;
        private Label lblPercent;
        private ListView lvOperations;
        private ColumnHeader Coperation;
        private ColumnHeader Cstatus;
        private ColumnHeader Cprogress;
        private RichTextBox txtLog;
    }
}
