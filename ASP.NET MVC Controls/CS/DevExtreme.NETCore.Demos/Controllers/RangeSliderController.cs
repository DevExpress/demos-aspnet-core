using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class RangeSliderController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
