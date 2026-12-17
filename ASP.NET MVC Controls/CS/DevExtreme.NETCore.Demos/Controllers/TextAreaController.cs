using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class TextAreaController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
