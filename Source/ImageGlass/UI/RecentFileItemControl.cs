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
using ImageGlass.Base.RecentFiles;
using System.ComponentModel;

namespace ImageGlass.UI;


/// <summary>
/// Represents a single recent file item control.
/// </summary>
public class RecentFileItemControl : UserControl
{
    private readonly RecentFileItem _item;
    private readonly int _thumbnailSize;
    private PictureBox? _picThumbnail;
    private Label? _lblFileName;
    private Label? _lblFilePath;
    private Button? _btnPin;
    private Button? _btnRemove;
    private Image? _thumbnail;
    private bool _isDisposed = false;


    /// <summary>
    /// Gets the recent file item.
    /// </summary>
    public RecentFileItem Item => _item;


    /// <summary>
    /// Occurs when the file is clicked.
    /// </summary>
    public event EventHandler<string>? FileClicked;

    /// <summary>
    /// Occurs when the pin state is toggled.
    /// </summary>
    public event EventHandler<RecentFileItem>? PinToggle;

    /// <summary>
    /// Occurs when the remove button is clicked.
    /// </summary>
    public event EventHandler<RecentFileItem>? RemoveClick;


    public RecentFileItemControl(RecentFileItem item, int thumbnailSize)
    {
        _item = item;
        _thumbnailSize = thumbnailSize;

        InitializeControl();
        _ = LoadThumbnailAsync();
    }


    private void InitializeControl()
    {
        this.DoubleBuffered = true;
        this.BackColor = Color.Transparent;
        this.Height = _thumbnailSize + 16;
        this.Padding = new Padding(8, 8, 8, 8);
        this.Cursor = Cursors.Hand;

        var exists = _item.Exists;


        _picThumbnail = new PictureBox
        {
            Size = new Size(_thumbnailSize, _thumbnailSize),
            Location = new Point(this.Padding.Left, this.Padding.Top),
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.LightGray,
            Cursor = Cursors.Hand,
        };
        _picThumbnail.Click += Control_Click;


        _lblFileName = new Label
        {
            Text = _item.FileName,
            AutoSize = false,
            Location = new Point(_picThumbnail.Right + 10, this.Padding.Top + 5),
            Height = 22,
            ForeColor = exists ? SystemColors.ControlText : SystemColors.GrayText,
            Font = new Font(this.Font.FontFamily, 10f, FontStyle.Regular),
            AutoEllipsis = true,
            Cursor = Cursors.Hand,
        };
        _lblFileName.Click += Control_Click;


        _lblFilePath = new Label
        {
            Text = _item.DirectoryName,
            AutoSize = false,
            Location = new Point(_picThumbnail.Right + 10, _lblFileName.Bottom + 2),
            Height = 18,
            ForeColor = SystemColors.GrayText,
            Font = new Font(this.Font.FontFamily, 8f, FontStyle.Regular),
            AutoEllipsis = true,
            Cursor = Cursors.Hand,
        };
        _lblFilePath.Click += Control_Click;


        var pinText = _item.IsPinned ? "📌" : "📎";
        _btnPin = new Button
        {
            Text = pinText,
            Size = new Size(28, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = _item.IsPinned ? Color.Goldenrod : SystemColors.GrayText,
            Font = new Font(this.Font.FontFamily, 12f),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _btnPin.FlatAppearance.BorderSize = 0;
        _btnPin.Click += BtnPin_Click;
        _btnPin.MouseEnter += Btn_MouseEnter;
        _btnPin.MouseLeave += Btn_MouseLeave;


        _btnRemove = new Button
        {
            Text = "✕",
            Size = new Size(28, 28),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = SystemColors.GrayText,
            Font = new Font(this.Font.FontFamily, 10f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        _btnRemove.FlatAppearance.BorderSize = 0;
        _btnRemove.Click += BtnRemove_Click;
        _btnRemove.MouseEnter += Btn_MouseEnter;
        _btnRemove.MouseLeave += BtnRemove_MouseLeave;


        this.Controls.Add(_picThumbnail);
        this.Controls.Add(_lblFileName);
        this.Controls.Add(_lblFilePath);
        this.Controls.Add(_btnPin);
        this.Controls.Add(_btnRemove);

        this.Click += Control_Click;
        this.MouseEnter += Control_MouseEnter;
        this.MouseLeave += Control_MouseLeave;
    }


    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);

        if (_lblFileName != null && _lblFilePath != null && _btnPin != null && _btnRemove != null)
        {
            var rightMargin = 70;
            var labelWidth = this.Width - _thumbnailSize - 30 - rightMargin;

            if (labelWidth > 0)
            {
                _lblFileName.Width = labelWidth;
                _lblFilePath.Width = labelWidth;
            }

            _btnPin.Location = new Point(this.Width - 65, this.Padding.Top + (_thumbnailSize - _btnPin.Height) / 2);
            _btnRemove.Location = new Point(this.Width - 35, this.Padding.Top + (_thumbnailSize - _btnRemove.Height) / 2);
        }
    }


    private async Task LoadThumbnailAsync()
    {
        if (_isDisposed || string.IsNullOrEmpty(_item.FilePath) || !_item.Exists)
        {
            ShowPlaceholder();
            return;
        }

        try
        {
            var thumbnail = await Task.Run(() =>
            {
                try
                {
                    using var bmp = new Bitmap(_thumbnailSize, _thumbnailSize);
                    using var g = Graphics.FromImage(bmp);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                    using var original = Image.FromFile(_item.FilePath);
                    var ratio = Math.Min(
                        (float)_thumbnailSize / original.Width,
                        (float)_thumbnailSize / original.Height);
                    var newWidth = (int)(original.Width * ratio);
                    var newHeight = (int)(original.Height * ratio);
                    var x = (_thumbnailSize - newWidth) / 2;
                    var y = (_thumbnailSize - newHeight) / 2;

                    g.DrawImage(original, new Rectangle(x, y, newWidth, newHeight));
                    return bmp;
                }
                catch
                {
                    return null;
                }
            });

            if (_isDisposed)
            {
                thumbnail?.Dispose();
                return;
            }

            if (thumbnail != null && _picThumbnail != null)
            {
                _thumbnail = thumbnail;
                _picThumbnail.Image = thumbnail;
                _picThumbnail.BackColor = Color.Transparent;
            }
            else
            {
                ShowPlaceholder();
            }
        }
        catch
        {
            ShowPlaceholder();
        }
    }


    private void ShowPlaceholder()
    {
        if (_isDisposed || _picThumbnail == null) return;

        _picThumbnail.BackColor = Color.LightGray;
        _picThumbnail.Image = null;
    }


    private void Control_Click(object? sender, EventArgs e)
    {
        if (_item.Exists)
        {
            FileClicked?.Invoke(this, _item.FilePath);
        }
        else
        {
            RemoveClick?.Invoke(this, _item);
        }
    }


    private void BtnPin_Click(object? sender, EventArgs e)
    {
        PinToggle?.Invoke(this, _item);
    }


    private void BtnRemove_Click(object? sender, EventArgs e)
    {
        RemoveClick?.Invoke(this, _item);
    }


    private void Control_MouseEnter(object? sender, EventArgs e)
    {
        this.BackColor = SystemColors.ControlLight;
    }


    private void Control_MouseLeave(object? sender, EventArgs e)
    {
        this.BackColor = Color.Transparent;
    }


    private void Btn_MouseEnter(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            btn.BackColor = SystemColors.ControlDark;
        }
    }


    private void Btn_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            btn.BackColor = Color.Transparent;
        }
    }


    private void BtnRemove_MouseLeave(object? sender, EventArgs e)
    {
        if (sender is Button btn)
        {
            btn.BackColor = Color.Transparent;
            btn.ForeColor = SystemColors.GrayText;
        }
    }


    protected override void Dispose(bool disposing)
    {
        _isDisposed = true;
        if (disposing)
        {
            _thumbnail?.Dispose();
            _picThumbnail?.Dispose();
            _lblFileName?.Dispose();
            _lblFilePath?.Dispose();
            _btnPin?.Dispose();
            _btnRemove?.Dispose();
        }
        base.Dispose(disposing);
    }
}
