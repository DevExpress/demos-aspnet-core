using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class SplitterController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
