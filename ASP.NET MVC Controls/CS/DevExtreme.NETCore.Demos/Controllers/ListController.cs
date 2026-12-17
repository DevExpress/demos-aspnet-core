using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ListController : Controller {
        [HttpGet]
        public ActionResult WebAPI() {
            return View();
        }

        [HttpGet]
        public ActionResult ItemDeletion() {
            return View();
        }

        [HttpGet]
        public ActionResult Grouping() {
            return View(SampleData.ListGroupedData);
        }

        [HttpGet]
        public ActionResult ItemTemplate() {
            return View(SampleData.ListProducts);
        }

        [HttpGet]
        public ActionResult Search() {
            return View(SampleData.ListProducts);
        }

        [HttpGet]
        public ActionResult Selection() {
            return View(SampleData.ListPlainData.Take(50));
        }

        [HttpGet]
        public ActionResult DragAndDrop() {
            return View();
        }
    }
}
