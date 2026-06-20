namespace FolderCheckerMVC.Models
{
    public class RootPath
    {
        public string FullPath { get; set; }
        public List<RootFolder> Folders { get; set; } = new();
        public List<RootFile> Files { get; set; } = new();

        public override bool Equals(object obj) =>
            obj is RootPath other && FullPath == other.FullPath;
        public override int GetHashCode() => HashCode.Combine(FullPath);
    }
}
