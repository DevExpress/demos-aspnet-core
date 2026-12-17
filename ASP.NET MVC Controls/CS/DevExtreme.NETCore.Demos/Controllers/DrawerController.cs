using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class DrawerController : Controller {
        [HttpGet]
        public ActionResult LeftOrRightPosition() {
            return View(SampleData.NavigationItemsWithIcon);
        }

        [HttpGet]
        public ActionResult TopOrBottomPosition() {
            return View(SampleData.NavigationItems);
        }
    }
}
