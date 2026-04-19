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

namespace ImageGlass.Base.RecentFiles;

/// <summary>
/// Manages the list of recently opened files.
/// </summary>
public class RecentFilesManager
{
    private readonly object _lock = new();
    private List<RecentFileItem> _items = [];

    /// <summary>
    /// Occurs when the recent files list changes.
    /// </summary>
    public event EventHandler? RecentFilesChanged;

    /// <summary>
    /// Gets or sets the maximum number of recent files to keep.
    /// </summary>
    public int MaxItems { get; set; } = 20;

    /// <summary>
    /// Gets or sets whether to enable the recent files feature.
    /// </summary>
    public bool IsEnabled { get; set; } = true;

    /// <summary>
    /// Gets the list of recent file items.
    /// Pinned items are returned first, sorted by last opened time (newest first).
    /// </summary>
    public List<RecentFileItem> Items
    {
        get
        {
            lock (_lock)
            {
                return _items
                    .OrderByDescending(i => i.IsPinned)
                    .ThenByDescending(i => i.LastOpened)
                    .ToList();
            }
        }
    }

    /// <summary>
    /// Gets the list of pinned recent file items.
    /// </summary>
    public List<RecentFileItem> PinnedItems
    {
        get
        {
            lock (_lock)
            {
                return _items
                    .Where(i => i.IsPinned)
                    .OrderByDescending(i => i.LastOpened)
                    .ToList();
            }
        }
    }

    /// <summary>
    /// Gets the list of unpinned (regular) recent file items.
    /// </summary>
    public List<RecentFileItem> UnpinnedItems
    {
        get
        {
            lock (_lock)
            {
                return _items
                    .Where(i => !i.IsPinned)
                    .OrderByDescending(i => i.LastOpened)
                    .ToList();
            }
        }
    }

    /// <summary>
    /// Adds a file to the recent files list.
    /// If the file already exists, its last opened time is updated.
    /// </summary>
    /// <param name="filePath">The full path of the file to add.</param>
    public void AddFile(string filePath)
    {
        if (!IsEnabled) return;
        if (string.IsNullOrWhiteSpace(filePath)) return;

        var normalizedPath = BHelper.ResolvePath(filePath);
        if (string.IsNullOrEmpty(normalizedPath)) return;

        lock (_lock)
        {
            var existingItem = _items.FirstOrDefault(i =>
                i.FilePath.Equals(normalizedPath, StringComparison.OrdinalIgnoreCase));

            if (existingItem != null)
            {
                existingItem.LastOpened = DateTime.Now;
            }
            else
            {
                _items.Add(new RecentFileItem
                {
                    FilePath = normalizedPath,
                    LastOpened = DateTime.Now,
                    IsPinned = false
                });
            }

            TrimList();
        }

        OnRecentFilesChanged();
    }

    /// <summary>
    /// Removes a file from the recent files list.
    /// </summary>
    /// <param name="filePath">The full path of the file to remove.</param>
    public bool RemoveFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;

        var normalizedPath = BHelper.ResolvePath(filePath);
        if (string.IsNullOrEmpty(normalizedPath)) return false;

        bool removed = false;
        lock (_lock)
        {
            var itemToRemove = _items.FirstOrDefault(i =>
                i.FilePath.Equals(normalizedPath, StringComparison.OrdinalIgnoreCase));

            if (itemToRemove != null)
            {
                removed = _items.Remove(itemToRemove);
            }
        }

        if (removed)
        {
            OnRecentFilesChanged();
        }

        return removed;
    }

    /// <summary>
    /// Toggles the pinned state of a file.
    /// </summary>
    /// <param name="filePath">The full path of the file.</param>
    /// <returns>True if the file was found and its state was toggled; otherwise, false.</returns>
    public bool TogglePin(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;

        var normalizedPath = BHelper.ResolvePath(filePath);
        if (string.IsNullOrEmpty(normalizedPath)) return false;

        bool toggled = false;
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i =>
                i.FilePath.Equals(normalizedPath, StringComparison.OrdinalIgnoreCase));

            if (item != null)
            {
                item.IsPinned = !item.IsPinned;
                toggled = true;
            }
        }

        if (toggled)
        {
            OnRecentFilesChanged();
        }

        return toggled;
    }

    /// <summary>
    /// Pins a file.
    /// </summary>
    /// <param name="filePath">The full path of the file.</param>
    /// <returns>True if the file was found and pinned; otherwise, false.</returns>
    public bool PinFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;

        var normalizedPath = BHelper.ResolvePath(filePath);
        if (string.IsNullOrEmpty(normalizedPath)) return false;

        bool changed = false;
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i =>
                i.FilePath.Equals(normalizedPath, StringComparison.OrdinalIgnoreCase));

            if (item != null && !item.IsPinned)
            {
                item.IsPinned = true;
                changed = true;
            }
        }

        if (changed)
        {
            OnRecentFilesChanged();
        }

        return changed;
    }

    /// <summary>
    /// Unpins a file.
    /// </summary>
    /// <param name="filePath">The full path of the file.</param>
    /// <returns>True if the file was found and unpinned; otherwise, false.</returns>
    public bool UnpinFile(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath)) return false;

        var normalizedPath = BHelper.ResolvePath(filePath);
        if (string.IsNullOrEmpty(normalizedPath)) return false;

        bool changed = false;
        lock (_lock)
        {
            var item = _items.FirstOrDefault(i =>
                i.FilePath.Equals(normalizedPath, StringComparison.OrdinalIgnoreCase));

            if (item != null && item.IsPinned)
            {
                item.IsPinned = false;
                changed = true;
            }
        }

        if (changed)
        {
            OnRecentFilesChanged();
        }

        return changed;
    }

    /// <summary>
    /// Clears all recent files, including pinned ones.
    /// </summary>
    public void ClearAll()
    {
        lock (_lock)
        {
            _items.Clear();
        }
        OnRecentFilesChanged();
    }

    /// <summary>
    /// Clears only unpinned (regular) recent files. Pinned files are kept.
    /// </summary>
    public void ClearUnpinned()
    {
        lock (_lock)
        {
            _items = _items.Where(i => i.IsPinned).ToList();
        }
        OnRecentFilesChanged();
    }

    /// <summary>
    /// Removes files that no longer exist from the list.
    /// </summary>
    /// <returns>The number of files removed.</returns>
    public int RemoveMissingFiles()
    {
        int removedCount = 0;
        lock (_lock)
        {
            var itemsToRemove = _items.Where(i => !i.Exists).ToList();
            removedCount = itemsToRemove.Count;
            foreach (var item in itemsToRemove)
            {
                _items.Remove(item);
            }
        }

        if (removedCount > 0)
        {
            OnRecentFilesChanged();
        }

        return removedCount;
    }

    /// <summary>
    /// Loads recent files from a JSON string.
    /// </summary>
    /// <param name="json">The JSON string to load from.</param>
    public void LoadFromJson(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            lock (_lock)
            {
                _items = [];
            }
            return;
        }

        try
        {
            var items = BHelper.ParseJson<List<RecentFileItem>>(json);
            if (items != null)
            {
                lock (_lock)
                {
                    _items = items;
                    TrimList();
                }
                OnRecentFilesChanged();
            }
        }
        catch
        {
            lock (_lock)
            {
                _items = [];
            }
        }
    }

    /// <summary>
    /// Saves the recent files list to a JSON string.
    /// </summary>
    /// <returns>A JSON string representing the recent files list.</returns>
    public string SaveToJson()
    {
        lock (_lock)
        {
            return BHelper.ToJson(_items) ?? "[]";
        }
    }

    /// <summary>
    /// Trims the list to respect MaxItems, keeping pinned files.
    /// </summary>
    private void TrimList()
    {
        if (MaxItems <= 0) return;

        var pinnedCount = _items.Count(i => i.IsPinned);
        var maxUnpinned = Math.Max(0, MaxItems - pinnedCount);

        _items = _items
            .OrderByDescending(i => i.IsPinned)
            .ThenByDescending(i => i.LastOpened)
            .Take(pinnedCount + maxUnpinned)
            .ToList();
    }

    /// <summary>
    /// Raises the RecentFilesChanged event.
    /// </summary>
    protected virtual void OnRecentFilesChanged()
    {
        RecentFilesChanged?.Invoke(this, EventArgs.Empty);
    }
}
