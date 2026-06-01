using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace FileManager;

internal class FileManagerService
{
    public FileManagerService()
    {
        Debug.WriteLine("FileManagerService installed.");
    }

    /// <summary>
    /// Wrapper function for future extension e.g. remote drives.
    /// </summary>
    /// <returns>Drives available on current computer.</returns>
    public DriveInfo[] GetDrives()
    {
        DriveInfo[] allDrives = DriveInfo.GetDrives();
        return allDrives;
    }

    public void GetSubDirectories(DirectoryInfo di, TreeNodeCollection tnc)
    {
        DirectoryInfo[] subdir = di.GetDirectories();
        if (subdir != null)
            foreach (DirectoryInfo subdirInfo in subdir)
                tnc.Add(subdirInfo.Name);
    }

    /// <summary>
    /// Gets the files of a specific directory, usually for DriveView.listView
    /// </summary>
    public string GetFiles()
    {
        return "Test1";
    }
};

