namespace FileManager.Helpers;

public static class InputDialog
{
    // بترجع النص لو ضغط OK، أو null لو ضغط Cancel
    public static string? Show(string title, string message, string defaultText)
    {
        Form form = new Form();
        form.Text = title;
        form.ClientSize = new Size(380, 130);
        form.FormBorderStyle = FormBorderStyle.FixedDialog;
        form.StartPosition = FormStartPosition.CenterParent;
        form.MaximizeBox = false;
        form.MinimizeBox = false;
        form.ShowInTaskbar = false;

        Label label = new Label();
        label.Text = message;
        label.Location = new Point(15, 15);
        label.AutoSize = true;

        TextBox textBox = new TextBox();
        textBox.Text = defaultText;
        textBox.Location = new Point(15, 42);
        textBox.Width = 350;

        Button ok = new Button();
        ok.Text = "OK";
        ok.DialogResult = DialogResult.OK;
        ok.Location = new Point(195, 85);

        Button cancel = new Button();
        cancel.Text = "Cancel";
        cancel.DialogResult = DialogResult.Cancel;
        cancel.Location = new Point(285, 85);

        form.AcceptButton = ok;
        form.CancelButton = cancel;

        form.Controls.Add(label);
        form.Controls.Add(textBox);
        form.Controls.Add(ok);
        form.Controls.Add(cancel);

        DialogResult result = form.ShowDialog();
        string? text = result == DialogResult.OK ? textBox.Text.Trim() : null;

        form.Dispose();
        return text;
    }
}