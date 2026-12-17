using DevExtreme.NETCore.Demos.Models.FileManagement;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class FileManagerController : Controller {
        [HttpGet]
        public IActionResult Overview() {
            return View();
        }
        [HttpGet]
        public IActionResult BindingToFileSystem() {
            return View();
        }
        [HttpGet]
        public IActionResult BindingToHierarchicalStructure() {
            return View();
        }
        [HttpGet]
        public IActionResult BindingToEF() {
            return View();
        }
        [HttpGet]
        public IActionResult CustomThumbnails() {
            return View();
        }
        [HttpGet]
        public IActionResult UICustomization() {
            return View();
        }
    }
}
