namespace ImageGlass.UI;

partial class RecentFilesPanel
{
    private System.ComponentModel.IContainer components = null;

    private Panel PnlToolBar;
    private Label LblTitle;
    private Button BtnClearAll;
    private Button BtnClearUnpinned;
    private Button BtnOpenSettings;
    private Panel PnlItems;
    private Panel PnlEmpty;
    private Label LblEmptyText;
    private LinkLabel LnkOpenFile;


    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }


    private void InitializeComponent()
    {
        this.PnlToolBar = new Panel();
        this.LblTitle = new Label();
        this.BtnOpenSettings = new Button();
        this.BtnClearUnpinned = new Button();
        this.BtnClearAll = new Button();
        this.PnlItems = new Panel();
        this.PnlEmpty = new Panel();
        this.LblEmptyText = new Label();
        this.LnkOpenFile = new LinkLabel();
        this.PnlToolBar.SuspendLayout();
        this.PnlEmpty.SuspendLayout();
        this.SuspendLayout();

        this.PnlToolBar.BackColor = SystemColors.Control;
        this.PnlToolBar.Controls.Add(this.LblTitle);
        this.PnlToolBar.Controls.Add(this.BtnOpenSettings);
        this.PnlToolBar.Controls.Add(this.BtnClearUnpinned);
        this.PnlToolBar.Controls.Add(this.BtnClearAll);
        this.PnlToolBar.Dock = DockStyle.Top;
        this.PnlToolBar.Height = 36;
        this.PnlToolBar.Padding = new Padding(5);

        this.LblTitle.AutoSize = true;
        this.LblTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        this.LblTitle.Location = new Point(10, 8);
        this.LblTitle.Name = "LblTitle";
        this.LblTitle.Size = new Size(85, 19);
        this.LblTitle.Text = "Recent files";

        this.BtnOpenSettings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.BtnOpenSettings.FlatStyle = FlatStyle.Flat;
        this.BtnOpenSettings.Font = new Font("Segoe UI", 8F);
        this.BtnOpenSettings.Location = new Point(380, 5);
        this.BtnOpenSettings.Size = new Size(70, 26);
        this.BtnOpenSettings.Text = "Settings";
        this.BtnOpenSettings.UseVisualStyleBackColor = true;
        this.BtnOpenSettings.Click += BtnOpenSettings_Click;

        this.BtnClearUnpinned.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.BtnClearUnpinned.FlatStyle = FlatStyle.Flat;
        this.BtnClearUnpinned.Font = new Font("Segoe UI", 8F);
        this.BtnClearUnpinned.Location = new Point(290, 5);
        this.BtnClearUnpinned.Size = new Size(85, 26);
        this.BtnClearUnpinned.Text = "Clear unpinned";
        this.BtnClearUnpinned.UseVisualStyleBackColor = true;
        this.BtnClearUnpinned.Click += BtnClearUnpinned_Click;

        this.BtnClearAll.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        this.BtnClearAll.FlatStyle = FlatStyle.Flat;
        this.BtnClearAll.Font = new Font("Segoe UI", 8F);
        this.BtnClearAll.Location = new Point(220, 5);
        this.BtnClearAll.Size = new Size(65, 26);
        this.BtnClearAll.Text = "Clear all";
        this.BtnClearAll.UseVisualStyleBackColor = true;
        this.BtnClearAll.Click += BtnClearAll_Click;

        this.PnlItems.AutoScroll = true;
        this.PnlItems.Dock = DockStyle.Fill;
        this.PnlItems.Location = new Point(0, 36);
        this.PnlItems.Size = new Size(500, 400);
        this.PnlItems.SizeChanged += PnlItems_SizeChanged;

        this.PnlEmpty.Controls.Add(this.LblEmptyText);
        this.PnlEmpty.Controls.Add(this.LnkOpenFile);
        this.PnlEmpty.Dock = DockStyle.Fill;
        this.PnlEmpty.Location = new Point(0, 36);
        this.PnlEmpty.Size = new Size(500, 400);
        this.PnlEmpty.Visible = false;

        this.LblEmptyText.Anchor = AnchorStyles.None;
        this.LblEmptyText.AutoSize = false;
        this.LblEmptyText.Font = new Font("Segoe UI", 11F);
        this.LblEmptyText.ForeColor = SystemColors.GrayText;
        this.LblEmptyText.Location = new Point(50, 150);
        this.LblEmptyText.Size = new Size(400, 30);
        this.LblEmptyText.Text = "No recent files. Open some images first.";
        this.LblEmptyText.TextAlign = ContentAlignment.MiddleCenter;

        this.LnkOpenFile.Anchor = AnchorStyles.None;
        this.LnkOpenFile.AutoSize = true;
        this.LnkOpenFile.Font = new Font("Segoe UI", 10F);
        this.LnkOpenFile.Location = new Point(200, 190);
        this.LnkOpenFile.Size = new Size(100, 20);
        this.LnkOpenFile.Text = "Open image...";
        this.LnkOpenFile.TextAlign = ContentAlignment.MiddleCenter;
        this.LnkOpenFile.LinkClicked += LnkOpenFile_LinkClicked;

        this.AutoScaleMode = AutoScaleMode.Dpi;
        this.BackColor = SystemColors.Window;
        this.Controls.Add(this.PnlItems);
        this.Controls.Add(this.PnlEmpty);
        this.Controls.Add(this.PnlToolBar);
        this.DoubleBuffered = true;
        this.Name = "RecentFilesPanel";
        this.Size = new Size(500, 436);
        this.PnlToolBar.ResumeLayout(false);
        this.PnlToolBar.PerformLayout();
        this.PnlEmpty.ResumeLayout(false);
        this.PnlEmpty.PerformLayout();
        this.ResumeLayout(false);
    }
}
