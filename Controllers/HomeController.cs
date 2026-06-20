using FolderCheckerMVC.Interfaces;
using FolderCheckerMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace FolderCheckerMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IComparator _comparator;
        private readonly IRootMapper _mapper;
        private readonly ISerializer _serializer;
        public HomeController(IComparator comparator, IRootMapper mapper, ISerializer serializer)
        {
            _comparator = comparator;
            _mapper = mapper;
            _serializer = serializer;
        }
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult ReadFolder(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            { 
                return RedirectToAction("Error");
            }
            return View(_mapper.GetAllFoldersAndFiles(folderPath));
        }

        [HttpPost]
        public IActionResult AnalyzeFolder(string folderPath)
        {   
            if (!Directory.Exists(folderPath) || !System.IO.File.Exists(Directory.GetCurrentDirectory() + "\\Json.txt"))
            {
                return RedirectToAction("Error");
            }
            var analyzedPath = _mapper.GetAllFoldersAndFiles(folderPath);
            var savedPath = _serializer.DeserializePath("Json.txt");
            if (analyzedPath != savedPath)
            {
                RedirectToAction("Home");
            }

            return View(_comparator.Compare(savedPath, analyzedPath));
        }

        [HttpPost]
        public IActionResult SaveData(string modelData)
        {
            _serializer.SaveJSON(modelData, "Json.txt");
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel());
        }
    }
}


