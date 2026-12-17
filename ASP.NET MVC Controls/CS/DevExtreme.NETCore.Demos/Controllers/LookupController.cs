using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class LookupController : Controller {
        [HttpGet]
        public ActionResult Basics() {
            return View(SampleData.EmployeesList);
        }

        [HttpGet]
        public ActionResult Templates() {
            return View(SampleData.DataGridEmployees.Take(9));
        }

        [HttpGet]
        public ActionResult EventHandling() {
            return View(SampleData.DataGridEmployees.Take(9));
        }
    }
}
