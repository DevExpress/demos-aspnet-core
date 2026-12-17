using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class SpeechToTextController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
