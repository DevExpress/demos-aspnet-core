using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class CheckBoxController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
