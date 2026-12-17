using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class MapController : Controller {
        [HttpGet]
        public ActionResult ProvidersAndTypes() {
            return View();
        }
        [HttpGet]
        public ActionResult Markers() {
            return View();
        }
        [HttpGet]
        public ActionResult Routes() {
            return View();
        }
        [HttpGet]
        public ActionResult OpenStreetMapProvider() {
            return View();
        }
    }
}
