using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class FilterBuilderController : Controller {
        [HttpGet]
        public IActionResult WithDataGrid() {
            return View(SampleData.DataGridProducts);
        }

        [HttpGet]
        public ActionResult WithList() {
            return View(SampleData.ListProducts);
        }

        [HttpGet]
        public ActionResult Customization() {
            return View();
        }
    }
}
