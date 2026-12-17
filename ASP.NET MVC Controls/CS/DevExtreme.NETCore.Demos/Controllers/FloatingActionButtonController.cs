using System.Linq;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.DataGrid;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class FloatingActionButtonController : Controller {
        [HttpGet]
        public IActionResult Overview() {
            return View();
        }
    }
}
