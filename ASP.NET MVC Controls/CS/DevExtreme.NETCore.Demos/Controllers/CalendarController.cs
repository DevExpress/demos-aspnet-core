using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class CalendarController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
        [HttpGet]
        public ActionResult MultipleSelection() {
            return View();
        }
    }
}
