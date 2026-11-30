namespace FileManager;

public class TextEditorForm : Form
{
    private TextBox _box;

    // النص اللي في المحرر
    public string Content
    {
        get { return _box.Text; }
    }

    public TextEditorForm(string fileName, string text, bool readOnly)
    {
        Text = (readOnly ? "Read: " : "Write: ") + fileName;
        Size = new Size(800, 560);
        StartPosition = FormStartPosition.CenterParent;

        _box = new TextBox();
        _box.Multiline = true;
        _box.ScrollBars = ScrollBars.Both;
        _box.WordWrap = false;
        _box.Dock = DockStyle.Fill;
        _box.Font = new Font("Consolas", 10F);
        _box.ReadOnly = readOnly;
        _box.Text = text;

        Panel bottom = new Panel();
        bottom.Dock = DockStyle.Bottom;
        bottom.Height = 50;

        Button close = new Button();
        close.Text = readOnly ? "Close" : "Cancel";
        close.DialogResult = DialogResult.Cancel;
        close.Location = new Point(690, 10);
        close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        bottom.Controls.Add(close);
        CancelButton = close;

        if (!readOnly)
        {
            Button save = new Button();
            save.Text = "Save";
            save.DialogResult = DialogResult.OK;
            save.Location = new Point(600, 10);
            save.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            bottom.Controls.Add(save);
        }

        Controls.Add(_box);
        Controls.Add(bottom);
    }
}