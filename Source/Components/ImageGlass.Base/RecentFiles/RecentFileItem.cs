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

using System.Text.Json.Serialization;

namespace ImageGlass.Base.RecentFiles;

/// <summary>
/// Represents a single recently opened file item.
/// </summary>
public class RecentFileItem
{
    /// <summary>
    /// Gets or sets the full path of the file.
    /// </summary>
    public string FilePath { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date and time when the file was last opened.
    /// </summary>
    public DateTime LastOpened { get; set; } = DateTime.Now;

    /// <summary>
    /// Gets or sets a value indicating whether this file is pinned.
    /// Pinned files are always shown at the top of the list.
    /// </summary>
    public bool IsPinned { get; set; } = false;

    /// <summary>
    /// Gets or sets the thumbnail cache path (if available).
    /// </summary>
    public string? ThumbnailPath { get; set; }

    /// <summary>
    /// Gets a value indicating whether the file still exists.
    /// </summary>
    [JsonIgnore]
    public bool Exists => File.Exists(FilePath);

    /// <summary>
    /// Gets the file name of the file.
    /// </summary>
    [JsonIgnore]
    public string FileName => Path.GetFileName(FilePath);

    /// <summary>
    /// Gets the directory name of the file.
    /// </summary>
    [JsonIgnore]
    public string DirectoryName => Path.GetDirectoryName(FilePath) ?? string.Empty;
}
