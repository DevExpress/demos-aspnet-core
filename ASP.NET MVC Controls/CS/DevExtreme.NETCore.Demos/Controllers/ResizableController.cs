using System.Linq;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ResizableController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View(SampleData.Orders);
        }
    }
}
