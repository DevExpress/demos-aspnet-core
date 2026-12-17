using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ProgressBarController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
    }
}
