using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class NumberBoxController : Controller {
        [HttpGet]
        public ActionResult Formatting() {
            return View();
        }
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
