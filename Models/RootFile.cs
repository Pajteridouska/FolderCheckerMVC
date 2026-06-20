namespace FolderCheckerMVC.Models
{
    public class RootFile
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public DateTime LastChange { get; set; }
        public int Version { get; set; }

        public override bool Equals(object obj) =>
            obj is RootFile other && FullPath == other.FullPath;

        public override int GetHashCode() => HashCode.Combine(FullPath);
    }
}
