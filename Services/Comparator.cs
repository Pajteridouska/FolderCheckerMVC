using FolderCheckerMVC.DTO;
using FolderCheckerMVC.Interfaces;
using FolderCheckerMVC.Models;

namespace FolderCheckerMVC.Services
{
    public class Comparator : IComparator
    {
        /// <summary>
        /// Took old and new path and compare them, return removed/added files and folders and changed files
        /// </summary>
        /// <param name="oldPath">Path from last analyse</param>
        /// <param name="newPath">New path from scan</param>
        /// <returns>Returns RootPath model with folder and file lists that were added, removed or changed</returns>
        public PathComparationDTO Compare(RootPath oldPath, RootPath newPath)
        {

            //Comparasion for folders
            var addedFolders = newPath.Folders.Except(oldPath.Folders).ToList();
            var deletedFolders = oldPath.Folders.Except(newPath.Folders).ToList();

            //Comaprasion for files
            var addedFiles = newPath.Files.Except(oldPath.Files).ToList();
            var deletedFiles = oldPath.Files.Except(newPath.Files).ToList();

            //Comparasion if files were changed
            var oldFiles = oldPath.Files.Intersect(newPath.Files).ToList();
            List<RootFile> changedFiles = new();

            foreach (var file in oldFiles)
            {
                var newFile = newPath.Files.FirstOrDefault(p => p.FullPath == file.FullPath);

                if (newFile.LastChange != file.LastChange)
                {
                    int index = newPath.Files.IndexOf(file);
                    newPath.Files[index].Version = file.Version + 1;
                    changedFiles.Add(newPath.Files[index]);
                }
            }

            return (new PathComparationDTO 
            { AddedFiles = addedFiles, 
              AddedFolders = addedFolders, 
              RemovedFiles = deletedFiles , 
              RemovedFolders = deletedFolders,
              ChangedFiles = changedFiles ,
              ComparedPath = newPath
            });
        }
    }
}
