namespace FolderCheckerMVC.Models
{
    public class RootFolder
    {
        public string Name { get; set; }
        public string FullPath { get; set; }

        public override bool Equals(object obj) =>
            obj is RootFolder other && FullPath == other.FullPath;

        public override int GetHashCode() => HashCode.Combine(FullPath);
    }
}
