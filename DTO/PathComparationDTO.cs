using FolderCheckerMVC.Models;

namespace FolderCheckerMVC.DTO
{
    public class PathComparationDTO
    {
        public RootPath ComparedPath { get; set; }
        public List<RootFolder> AddedFolders { get; set; } = new();
        public List<RootFolder> RemovedFolders { get; set; } = new();
        public List<RootFile> AddedFiles { get; set; } = new();
        public List<RootFile> RemovedFiles { get; set; } = new();
        public List<RootFile> ChangedFiles { get; set; } = new();
    }
}
