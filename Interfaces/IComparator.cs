using FolderCheckerMVC.DTO;
using FolderCheckerMVC.Models;

namespace FolderCheckerMVC.Interfaces
{
    public interface IComparator
    {
        public PathComparationDTO Compare(RootPath oldPath, RootPath newPath);
    }
}
