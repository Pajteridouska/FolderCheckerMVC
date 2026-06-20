using FolderCheckerMVC.Models;
using Newtonsoft.Json;

namespace FolderCheckerMVC.Interfaces
{
    public interface ISerializer
    {
        public void SerializePath(RootPath rootPath, string filePath);
        public RootPath DeserializePath(string filePath);
        public void SaveJSON(string JSON, string filePath);
    }
}
