/*
ImageGlass Project - Image viewer for Windows
Copyright (C) 2010 - 2026 DUONG DIEU PHAP
Project homepage: https://imageglass.org

This program is free software: you can redistribute it and/or modify
it under the terms of the GNU General Public License as published by
the Free Software Foundation, either version 3 of the License, or
(at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program.  If not, see <https://www.gnu.org/licenses/>.
*/
using ImageGlass.Base;
using ImageGlass.Base.RecentFiles;
using ImageGlass.Settings;
using System.ComponentModel;

namespace ImageGlass.UI;


/// <summary>
/// Recent files panel user control.
/// </summary>
public partial class RecentFilesPanel : UserControl
{
    private readonly List<RecentFileItemControl> _itemControls = [];
    private bool _isLoading = false;
    private readonly ToolTip _toolTip = new();
    private int _thumbnailSize = 96;
    private bool _isInitialized = false;

    /// <summary>
    /// Gets or sets the thumbnail size.
    /// </summary>
    [DefaultValue(96)]
    public int ThumbnailSize
    {
        get => _thumbnailSize;
        set
        {
            _thumbnailSize = value;
            RefreshItems();
        }
    }

    /// <summary>
    /// Occurs when a recent file is clicked.
    /// </summary>
    public event EventHandler<string>? FileClicked;

    /// <summary>
    /// Occurs when the recent files list changes.
    /// </summary>
    public event EventHandler? ListChanged;


    public RecentFilesPanel()
    {
        InitializeComponent();

        _toolTip.AutoPopDelay = 3000;
        _toolTip.InitialDelay = 500;
        _toolTip.ReshowDelay = 100;
        _toolTip.ShowAlways = true;

        // Hook up events
        LnkOpenFile.LinkClicked += LnkOpenFile_LinkClicked;
        BtnClearAll.Click += BtnClearAll_Click;
        BtnClearUnpinned.Click += BtnClearUnpinned_Click;
        BtnOpenSettings.Click += BtnOpenSettings_Click;
        PnlItems.SizeChanged += PnlItems_SizeChanged;
    }


    /// <summary>
    /// Initializes the panel.
    /// </summary>
    public void Initialize()
    {
        if (_isInitialized) return;
        _isInitialized = true;

        Config.RecentFilesManager.RecentFilesChanged += RecentFilesManager_RecentFilesChanged;
        RefreshItems();
    }


    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            Config.RecentFilesManager.RecentFilesChanged -= RecentFilesManager_RecentFilesChanged;
            _toolTip.Dispose();

            foreach (var ctrl in _itemControls)
            {
                ctrl.Dispose();
            }
            _itemControls.Clear();
        }

        base.Dispose(disposing);
    }


    private void RecentFilesManager_RecentFilesChanged(object? sender, EventArgs e)
    {
        if (InvokeRequired)
        {
            Invoke(() => RefreshItems());
        }
        else
        {
            RefreshItems();
        }
    }


    /// <summary>
    /// Refreshes the items list.
    /// </summary>
    public void RefreshItems()
    {
        if (_isLoading) return;

        _isLoading = true;

        try
        {
            SuspendLayout();

            foreach (var ctrl in _itemControls)
            {
                ctrl.FileClicked -= Item_FileClicked;
                ctrl.PinToggle -= Item_PinToggle;
                ctrl.RemoveClick -= Item_RemoveClick;
                ctrl.Dispose();
            }
            _itemControls.Clear();

            PnlItems.Controls.Clear();

            var items = Config.RecentFilesManager.Items;

            if (items.Count == 0)
            {
                LblTitle.Text = "Recent files";
                PnlEmpty.Visible = true;
                PnlItems.Visible = false;
                PnlToolBar.Visible = false;
            }
            else
            {
                LblTitle.Text = $"Recent files ({items.Count})";
                PnlEmpty.Visible = false;
                PnlItems.Visible = true;
                PnlToolBar.Visible = true;

                var pinnedCount = items.Count(i => i.IsPinned);
                var unpinnedCount = items.Count - pinnedCount;

                BtnClearUnpinned.Enabled = unpinnedCount > 0;

                int y = 0;
                bool addedSeparator = false;

                foreach (var item in items)
                {
                    if (!addedSeparator && !item.IsPinned && pinnedCount > 0)
                    {
                        var separator = new Label
                        {
                            Text = "────────────────────────",
                            AutoSize = false,
                            Height = 10,
                            Width = PnlItems.Width - 20,
                            Margin = new Padding(10, 5, 10, 5),
                            ForeColor = SystemColors.ControlLight,
                            BackColor = Color.Transparent,
                            TextAlign = ContentAlignment.MiddleCenter,
                        };
                        separator.Location = new Point(0, y);
                        y += separator.Height + 5;
                        PnlItems.Controls.Add(separator);
                        addedSeparator = true;
                    }

                    var itemCtrl = new RecentFileItemControl(item, _thumbnailSize)
                    {
                        Location = new Point(0, y),
                        Width = PnlItems.Width - 5,
                        Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right,
                    };

                    _toolTip.SetToolTip(itemCtrl, item.FilePath);
                    itemCtrl.FileClicked += Item_FileClicked;
                    itemCtrl.PinToggle += Item_PinToggle;
                    itemCtrl.RemoveClick += Item_RemoveClick;

                    _itemControls.Add(itemCtrl);
                    PnlItems.Controls.Add(itemCtrl);

                    y += itemCtrl.Height + 2;
                }
            }
        }
        finally
        {
            ResumeLayout(false);
            _isLoading = false;
        }
    }


    private void Item_FileClicked(object? sender, string e)
    {
        FileClicked?.Invoke(this, e);
    }


    private void Item_PinToggle(object? sender, RecentFileItem e)
    {
        Config.RecentFilesManager.TogglePin(e.FilePath);
        _ = Config.WriteAsync();
        ListChanged?.Invoke(this, EventArgs.Empty);
    }


    private void Item_RemoveClick(object? sender, RecentFileItem e)
    {
        Config.RecentFilesManager.RemoveFile(e.FilePath);
        _ = Config.WriteAsync();
        ListChanged?.Invoke(this, EventArgs.Empty);
    }


    private void BtnClearAll_Click(object sender, EventArgs e)
    {
        Config.RecentFilesManager.ClearAll();
        _ = Config.WriteAsync();
        ListChanged?.Invoke(this, EventArgs.Empty);
    }


    private void BtnClearUnpinned_Click(object sender, EventArgs e)
    {
        Config.RecentFilesManager.ClearUnpinned();
        _ = Config.WriteAsync();
        ListChanged?.Invoke(this, EventArgs.Empty);
    }


    private void BtnOpenSettings_Click(object sender, EventArgs e)
    {
        ImageGlass.Local.FrmMain?.IG_OpenSettings();
    }


    private void LnkOpenFile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        ImageGlass.Local.FrmMain?.IG_OpenFile();
    }


    private void PnlItems_SizeChanged(object sender, EventArgs e)
    {
        foreach (var ctrl in _itemControls)
        {
            ctrl.Width = PnlItems.Width - 5;
        }
    }
}
