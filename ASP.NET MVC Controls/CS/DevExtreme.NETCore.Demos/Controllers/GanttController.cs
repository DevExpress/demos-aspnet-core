using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class GanttController : Controller {
        [HttpGet]
        public IActionResult ContextMenu() {
            return View();
        }

        [HttpGet]
        public IActionResult Appearance() {
            return View();
        }

        [HttpGet]
        public IActionResult DataBinding() {
            return View();
        }

        [HttpGet]
        public IActionResult Overview() {
            return View();
        }

        [HttpGet]
        public IActionResult StripLines() {
            return View();
        }

        [HttpGet]
        public IActionResult Toolbar() {
            return View();
        }

        [HttpGet]
        public IActionResult Validation() {
            return View();
        }

        [HttpGet]
        public IActionResult TaskTemplate() {
            return View();
        }
        [HttpGet]
        public IActionResult ExportToPDF() {
            return View();
        }

        [HttpGet]
        public IActionResult Sorting() {
            return View();
        }

        [HttpGet]
        public IActionResult FilterRow() {
            return View();
        }

        [HttpGet]
        public IActionResult HeaderFilter() {
            return View();
        }
    }
}
