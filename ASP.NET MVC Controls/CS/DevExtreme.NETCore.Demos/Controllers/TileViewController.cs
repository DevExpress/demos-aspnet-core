using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class TileViewController : Controller {
        [HttpGet]
        public ActionResult Basics() {
            return View(SampleData.TileViewItems);
        }

        [HttpGet]
        public ActionResult Directions() {
            return View(SampleData.TileViewItems);
        }

        [HttpGet]
        public ActionResult ItemTemplate() {
            return View(SampleData.TileViewItems);
        }
    }
}
