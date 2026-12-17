using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ColorBoxController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
