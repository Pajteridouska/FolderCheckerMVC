using FolderCheckerMVC.Interfaces;
using FolderCheckerMVC.Models;
using Newtonsoft.Json;

namespace FolderCheckerMVC.Services
{
    public class Serializer : ISerializer
    {

        /// <summary>
        /// Took RootPath object, serialize it, then save as json to file
        /// </summary>
        /// <param name="rootPath">RootPath object to covert to Json</param>
        /// <param name="filePath">Path to save json file</param>
        public void SerializePath(RootPath rootPath, string filePath = "Json.txt")
        {
            string serialize = JsonConvert.SerializeObject(rootPath);
            File.WriteAllText(filePath, serialize);
        }

        /// <summary>
        /// Took path to file with saved json and returns RootPath object
        /// </summary>
        /// <param name="filePath">Path where json file is saved</param>
        /// <returns>Returns deserialized RootPath model</returns>
        public RootPath DeserializePath(string filePath = "Json.txt")
        {
            var json = File.ReadAllText(filePath);
            return JsonConvert.DeserializeObject<RootPath>(json);
        }

        /// <summary>
        /// Save Json string to sended path
        /// </summary>
        /// <param name="JSON">Json string to save</param>
        /// <param name="filePath">Path to save json</param>
        public void SaveJSON(string JSON, string filePath = "Json.txt")
        {
            File.WriteAllText(filePath, JSON);
        }
    }
}
