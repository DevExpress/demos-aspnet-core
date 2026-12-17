using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ToastController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View(SampleData.ListProducts.Where(e => e.ID > 3 && e.ID < 8));
        }

        [HttpGet]
        public ActionResult Stack() {
            return View();
        }
    }
}
