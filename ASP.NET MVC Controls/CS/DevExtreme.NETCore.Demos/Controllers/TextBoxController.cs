using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class TextBoxController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
