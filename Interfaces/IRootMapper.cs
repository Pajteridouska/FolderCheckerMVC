using FolderCheckerMVC.Models;

namespace FolderCheckerMVC.Interfaces
{
    public interface IRootMapper
    {
        public RootPath GetAllFoldersAndFiles(string path);
    }
}
