using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class DateBoxController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }

        [HttpGet]
        public ActionResult Formatting() {
            return View();
        }
    }
}
