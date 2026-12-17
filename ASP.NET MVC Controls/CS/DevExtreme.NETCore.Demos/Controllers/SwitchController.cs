using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class SwitchController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
