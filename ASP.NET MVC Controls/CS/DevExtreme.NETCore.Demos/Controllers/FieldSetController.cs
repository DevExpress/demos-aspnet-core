using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class FieldSetController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
