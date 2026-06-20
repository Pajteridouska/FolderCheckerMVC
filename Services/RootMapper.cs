using FolderCheckerMVC.Interfaces;
using FolderCheckerMVC.Models;

namespace FolderCheckerMVC.Services
{
    public class RootMapper : IRootMapper
    {
        /// <summary>
        /// Took path and scan all folders and files and return their lists
        /// </summary>
        /// <param name="path">Path where scan will happen</param>
        /// <returns>Returns RootPath model with folder and file lists</returns>
        public RootPath GetAllFoldersAndFiles(string path)
        {
            RootPath rootPath = new RootPath { FullPath = path };

            foreach (var folder in Directory.GetDirectories(rootPath.FullPath))
            {
                rootPath.Folders.Add(new RootFolder { Name = Path.GetFileName(folder), FullPath = folder });
            }

            foreach (var file in Directory.GetFiles(rootPath.FullPath))
            {
                rootPath.Files.Add(new RootFile { Name = Path.GetFileName(file), FullPath = file, LastChange = File.GetLastWriteTime(file), Version = 1 });
            }

            return rootPath;
        }
    }
}
