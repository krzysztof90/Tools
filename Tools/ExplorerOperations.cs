using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Tools;

namespace Tools
{
    public static class ExplorerOperations
    {
        private static Guid IID_IShellFolder = typeof(NativeMethods.IShellFolder).GUID;


        private static IntPtr PathToAbsolutePIDL(string path)
        {
            NativeMethods.IShellFolder desktopFolder = SHGetDesktopFolder();
            return GetShellFolderChildrenRelativePIDL(desktopFolder, path);
        }

        private static IntPtr GetShellFolderChildrenRelativePIDL(NativeMethods.IShellFolder parentFolder, string displayName)
        {
            uint pdwAttributes = 0;
            parentFolder.ParseDisplayName(IntPtr.Zero, null, displayName, out uint pchEaten, out IntPtr ppidl, ref pdwAttributes);

            return ppidl;
        }

        private static NativeMethods.IShellFolder PIDLToShellFolder(IntPtr pidl)
        {
            return PIDLToShellFolder(SHGetDesktopFolder(), pidl);
        }

        private static NativeMethods.IShellFolder SHGetDesktopFolder()
        {
            Marshal.ThrowExceptionForHR(NativeMethods.SHGetDesktopFolder_(out NativeMethods.IShellFolder result));
            return result;
        }

        private static NativeMethods.IShellFolder PIDLToShellFolder(NativeMethods.IShellFolder parent, IntPtr pidl)
        {
            int result = parent.BindToObject(pidl, null, ref IID_IShellFolder, out NativeMethods.IShellFolder folder);
            Marshal.ThrowExceptionForHR(result);
            return folder;
        }

        private static void SHOpenFolderAndSelectItems(IntPtr pidlFolder, IntPtr[] apidl, bool edit)
        {
            SHOpenFolderAndSelectItems(pidlFolder, apidl, edit ? 1 : 0);
        }

        private static void SHOpenFolderAndSelectItems(IntPtr pidlFolder, IntPtr[] apidl, int dwFlags)
        {
            uint cidl = (apidl != null) ? (uint)apidl.Length : 0U;
            int result = NativeMethods.SHOpenFolderAndSelectItems_(pidlFolder, cidl, apidl, dwFlags);
            Marshal.ThrowExceptionForHR(result);
        }

        private static IEnumerable<FileSystemInfo> PathToFileSystemInfo(IEnumerable<string> paths, Translator translator = null)
        {
            foreach (string path in paths)
            {
                string fixedPath = path;
                if (fixedPath.EndsWith(Path.DirectorySeparatorChar.ToString())
                    || fixedPath.EndsWith(Path.AltDirectorySeparatorChar.ToString()))
                {
                    fixedPath = fixedPath.Remove(fixedPath.Length - 1);
                }

                if (Directory.Exists(fixedPath))
                {
                    yield return new DirectoryInfo(fixedPath);
                }
                else if (File.Exists(fixedPath))
                {
                    yield return new FileInfo(fixedPath);
                }
                else
                {
                    throw new FileNotFoundException(String.Format(Translator.Translate(translator, "fileFolderNotExist", "The specified file or folder ({0}) doesn't exist"), fixedPath), fixedPath);
                }
            }
        }

        public static void ShowFilesOrFolders(IEnumerable<string> paths, Translator translator = null)
        {
            ShowFilesOrFolders(PathToFileSystemInfo(paths, translator));
        }

        public static void ShowFilesOrFolders(IEnumerable<FileSystemInfo> paths)
        {
            foreach (IGrouping<string, FileSystemInfo> explorerWindowPaths in paths.GroupBy(p => Path.GetDirectoryName(p.FullName)))
            {
                ShowFilesOrFolders(Path.GetDirectoryName(explorerWindowPaths.First().FullName), explorerWindowPaths.Select(fsi => fsi.Name).ToList());
            }
        }

        private static void ShowFilesOrFolders(string parentDirectory, ICollection<string> filenames)
        {
            IntPtr parentPidl = PathToAbsolutePIDL(parentDirectory);
            try
            {
                IntPtr[] filesPidl = filenames.Select(filename => GetShellFolderChildrenRelativePIDL(PIDLToShellFolder(parentPidl), filename)).ToArray();

                try
                {
                    SHOpenFolderAndSelectItems(parentPidl, filesPidl, false);
                }
                finally
                {
                    foreach (IntPtr pidl in filesPidl)
                    {
                        NativeMethods.ILFree(pidl);
                    }
                }
            }
            finally
            {
                NativeMethods.ILFree(parentPidl);
            }
        }
    }
}
