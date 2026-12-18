using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;

namespace Orbit;

/// <summary>Entry points for the extra tools (disk space map, convert, locked folders) and the Trash.</summary>
public partial class MainWindow
{
    internal static string PendingSpacePath;

    internal void OpenSpace(string path)
    {
        if (string.IsNullOrEmpty(path) || IsTag(path) || IsRemote(path) || Archives.IsArc(path)) path = Home;
        if (!SafeDirExists(path)) { Toast(L.T("That folder isn't available")); return; }
        new SpaceWindow(this, path).Show();
    }

    /// <summary>Navigate to a path from another window: folders open, files are selected in their folder.</summary>
    internal void ShowInOrbit(string path)
    {
        if (Directory.Exists(path)) Navigate(path);
        else if (File.Exists(path)) Navigate(Path.GetDirectoryName(path), path);
        else { Toast(L.T("That item isn't there any more")); return; }
        // bring Orbit to the front so the result is actually visible
        if (WindowState == WindowState.Minimized) WindowState = WindowState.Normal;
        Activate();
        ActiveList?.Focus();
    }

    internal void ToastFromSpace(string msg) => Toast(msg);

    internal static string PendingConvertPath;
    internal static (bool Locking, string Path)? PendingLock;

    /// <summary>Tools section of the ⋯ menu.</summary>
    void AddToolItems(ContextMenu menu)
    {
        bool local = current != null && !IsTag(current.Path) && !IsRemote(current.Path) && !Archives.IsArc(current.Path);
        var sel = Selected().Where(f => !f.IsRemote && !f.InArchive).ToList();
        menu.Items.Add(new Separator());
        menu.Items.Add(MI(L.T("Analyze disk space…"), "", () => OpenSpace(current?.Path), null, local));
        menu.Items.Add(MI(L.T("Convert selected…"), "", () => OpenConvert(sel), null, ConvertibleGroup(sel).Count > 0));
    }

    /// <summary>The selected files that can be converted together (same kind as the first convertible one).</summary>
    static List<string> ConvertibleGroup(IEnumerable<FileItem> sel)
    {
        var files = sel.Where(f => !f.IsDir && !f.IsRemote && !f.InArchive).Select(f => f.FullPath).ToList();
        var kind = files.Select(Converter.KindOf).FirstOrDefault(k => k != null);
        return kind == null ? new List<string>() : files.Where(p => Converter.KindOf(p) == kind).ToList();
    }

    internal void OpenConvert(IEnumerable<FileItem> sel) => OpenConvertPaths(ConvertibleGroup(sel));

    internal void OpenConvertPaths(List<string> paths)
    {
        if (paths.Count == 0) { Toast(L.T("Select pictures, videos or audio files to convert")); return; }
        new ConvertWindow(this, paths).Show(this);
    }

    /// <summary>File tools for the right-click menu (local files).</summary>
    void AddFileToolItems(ContextMenu menu, List<FileItem> localFiles)
    {
        var group = ConvertibleGroup(localFiles);
        if (group.Count > 0)
            menu.Items.Add(MI(group.Count == 1 ? L.T("Convert…") : L.F($"Convert {group.Count} files…"), "", () => OpenConvertPaths(group)));
        if (localFiles.Count == 1)
        {
            var f = localFiles[0];
            if (f.IsDir) menu.Items.Add(MI(L.T("Lock with password…"), "", () => OpenLock(f.FullPath, true)));
            else if (FolderLock.IsLockFile(f.FullPath)) menu.Items.Add(MI(L.T("Unlock…"), "", () => OpenLock(f.FullPath, false)));
        }
    }

    // ---------- locked folders ----------
    internal void OpenLock(string path, bool locking)
    {
        if (locking)
        {
            var full = Path.GetFullPath(path).TrimEnd('/');
            if (full.Length == 0) full = "/";
            var protectedRoots = new[] { "/", "/home", "/usr", "/etc", "/var", "/boot", "/opt", "/root", "/srv", "/bin", "/sbin", "/lib", "/lib64", "/tmp", Home };
            bool protectedDir = protectedRoots.Contains(full)
                || full.StartsWith("/usr/") || full.StartsWith("/etc/") || full.StartsWith("/boot/") || full.StartsWith("/proc/") || full.StartsWith("/sys/")
                || Drives.Any(d => Same(d.Path, full));
            if (protectedDir) { Toast(L.T("Orbit won't lock a drive, system folder or your whole home folder")); return; }
            if (!Directory.Exists(full)) { Toast(L.T("That folder isn't available")); return; }
        }
        else if (!File.Exists(path)) { Toast(L.T("That file isn't available")); return; }
        new LockWindow(this, path, locking).ShowDialog(this);
    }

    void AddDriveMenuItems(ContextMenu menu, SideItem s)
    {
        if (s.Kind != "drive") return;
        menu.Items.Add(MI(L.T("Analyze disk space"), "", () => OpenSpace(s.Path)));
        if (s.Removable || s.Glyph == "" || s.Glyph == "")
            menu.Items.Add(MI(L.T("Eject"), "", () => EjectDrive(s)));
    }

    async void EjectDrive(SideItem s)
    {
        if (current?.Path != null && (Same(current.Path, s.Path) || current.Path.StartsWith(s.Path.TrimEnd('/') + "/", StringComparison.Ordinal))) Navigate(Home);
        StopWatcher();
        var err = await Orbit.Drives.Eject(s.Device, s.Path);
        RefreshDrives();
        Toast(err == null ? L.F($"Ejected {s.Name} — it's safe to remove") : L.F($"Couldn't eject {s.Name}: {err}"));
    }

    async void MountIso(string path)
    {
        Toast(L.F($"Mounting “{Path.GetFileName(path)}”…"));
        var (mount, err) = await Orbit.Drives.MountImage(path);
        if (mount != null)
        {
            RefreshDrives();
            Navigate(mount);
            Toast(L.T("Mounted — right-click the drive in the sidebar to eject it"));
        }
        else Toast(L.T("Couldn't mount: ") + err);
    }

    // =====================================================================
    // Trash
    // =====================================================================
    static string RecycledHint => L.T("Restore the item first (right-click › Restore) to open or change it");

    void ShowRecycleMenu(ListBox list, Control anchor, List<FileItem> sel)
    {
        var menu = new ContextMenu();
        if (sel.Count == 0)
        {
            var (count, bytes) = RecycleBin.Totals();
            menu.Items.Add(MI(count == 0 ? L.T("The Trash is empty") : (count == 1 ? L.F($"1 item · {Fmt.Size(bytes)}") : L.F($"{count:N0} items · {Fmt.Size(bytes)}")), "", null, null, false));
            menu.Items.Add(new Separator());
            menu.Items.Add(MI(L.T("Restore all items"), "", () => RestoreRecycled(view.ToList()), null, view.Count > 0));
            menu.Items.Add(MI(L.T("Empty Trash…"), "", EmptyRecycleBin, null, count > 0));
            menu.Items.Add(new Separator());
            menu.Items.Add(MI(L.T("Refresh"), "", () => LoadCurrent(keepSelection: true), "F5"));
            menu.Items.Add(MI(L.T("Open in File Manager"), "", () => Try(() => Shell.Open("trash:///"))));
        }
        else
        {
            menu.Items.Add(MI(L.T("Restore"), "", () => RestoreRecycled(sel)));
            menu.Items.Add(MI(L.T("Preview"), "", TogglePreview, "Space", sel.Count == 1 && !sel[0].IsDir));
            menu.Items.Add(new Separator());
            if (sel.Count == 1)
                menu.Items.Add(MI(L.T("Show original folder"), "", () =>
                {
                    var dir = Path.GetDirectoryName(sel[0].OriginalPath);
                    if (SafeDirExists(dir)) Navigate(dir); else Toast(L.T("The original folder doesn't exist any more — Restore recreates it"));
                }));
            menu.Items.Add(MI(L.T("Delete permanently…"), "", () => DeleteRecycled(sel), "Delete"));
        }
        OpenMenu(menu, anchor ?? list, anchor != null);
    }

    void AddRecycleSideItems(ContextMenu menu, SideItem s)
    {
        menu.Items.Add(MI(L.T("Open"), "", () => OpenSide(s, false)));
        menu.Items.Add(MI(L.T("Open in new tab"), "", () => OpenSide(s, true)));
        menu.Items.Add(new Separator());
        menu.Items.Add(MI(L.T("Empty Trash…"), "", EmptyRecycleBin, null, RecycleBin.Totals().Count > 0));
        menu.Items.Add(MI(L.T("Open in File Manager"), "", () => Try(() => Shell.Open("trash:///"))));
    }

    async void RestoreRecycled(List<FileItem> sel)
    {
        if (sel.Count == 0) return;
        var (restored, errors) = await Task.Run(() => RecycleBin.Restore(sel));
        if (restored.Count > 0)
            Toast(restored.Count == 1 ? L.F($"Restored “{Path.GetFileName(restored[0])}” to {Path.GetDirectoryName(restored[0])}") : L.F($"Restored {restored.Count} items"));
        if (errors.Count > 0)
            await Dialog.Info(this, L.T("Restore"), L.T("Some items couldn't be restored:\n\n") + string.Join("\n", errors.Take(8)), warning: true);
        LoadCurrent(keepSelection: false);
    }

    async void DeleteRecycled(List<FileItem> sel)
    {
        sel = sel.Where(f => f.IsRecycled).ToList();
        if (sel.Count == 0) return;
        var msg = sel.Count == 1 ? L.F($"Permanently delete “{sel[0].Name}”?") : L.F($"Permanently delete these {sel.Count} items?");
        if (!await Dialog.Ask(this, L.T("Delete permanently"), msg + L.T("\n\nThey'll be gone for good — this can't be undone."), L.T("Delete"), L.T("Cancel"), warning: true, yesIsDefault: false)) return;
        var errors = await Task.Run(() => RecycleBin.DeleteForever(sel));
        if (errors.Count > 0)
            await Dialog.Info(this, L.T("Delete permanently"), L.T("Some items couldn't be deleted:\n\n") + string.Join("\n", errors.Take(8)), warning: true);
        else Toast(sel.Count == 1 ? L.F($"Deleted “{sel[0].Name}” permanently") : L.F($"Deleted {sel.Count} items permanently"));
        LoadCurrent(keepSelection: false);
    }

    async void EmptyRecycleBin()
    {
        var (count, bytes) = RecycleBin.Totals();
        if (count == 0) return;
        if (!await Dialog.Ask(this, L.T("Empty Trash"), (count == 1 ? L.F($"Permanently delete the 1 item in the Trash ({Fmt.Size(bytes)})?\n\nThis can't be undone.") : L.F($"Permanently delete all {count:N0} items in the Trash ({Fmt.Size(bytes)})?\n\nThis can't be undone.")),
                L.T("Empty Trash"), L.T("Cancel"), warning: true, yesIsDefault: false)) return;
        var errors = await Task.Run(RecycleBin.Empty);
        if (errors.Count > 0) Toast(L.F($"{errors.Count} item(s) couldn't be deleted: {errors[0]}"));
        else Toast(L.T("The Trash is empty"));
        if (RecycleBin.Is(current?.Path)) LoadCurrent(keepSelection: false);
    }

    /// <summary>Files dropped on the sidebar's Trash are moved to it.</summary>
    void RecycleDropped(IEnumerable<string> files)
    {
        var list = files.Where(p => !IsRemote(p) && !Archives.IsArc(p)).ToList();
        if (list.Count == 0) return;
        FileOps.Delete(list, true, this, () => Avalonia.Threading.Dispatcher.UIThread.Post(() =>
        {
            Toast(list.Count == 1 ? L.F($"Moved “{Path.GetFileName(list[0])}” to the Trash") : L.F($"Moved {list.Count} items to the Trash"));
            if (RecycleBin.Is(current?.Path)) LoadCurrent(keepSelection: true);
        }));
    }
}
