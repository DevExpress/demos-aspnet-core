using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class PopupController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View(SampleData.DataGridEmployees.Where(e => e.ID > 5 && e.ID < 10));
        }
        [HttpGet]
        public ActionResult Scrolling() {
            return View();
        }
    }
}
