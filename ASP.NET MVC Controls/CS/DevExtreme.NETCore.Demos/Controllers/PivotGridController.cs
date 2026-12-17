using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class PivotGridController : Controller {
        [HttpGet]
        public ActionResult SimpleArray() {
            return View();
        }
        [HttpGet]
        public ActionResult OLAPDataSource() {
            return View();
        }
        [HttpGet]
        public ActionResult StandaloneFieldChooser() {
            return View(SampleData.GetLayouts());
        }
        [HttpGet]
        public ActionResult IntegratedFieldChooser() {
            return View();
        }
        [HttpGet]
        public ActionResult FieldPanel() {
            return View();
        }
        [HttpGet]
        public ActionResult RunningTotals() {
            return View();
        }
        [HttpGet]
        public ActionResult SummaryDisplayModes() {
            return View();
        }
        [HttpGet]
        public ActionResult DrillDown() {
            return View();
        }
        [HttpGet]
        public ActionResult VirtualScrolling() {
            return View();
        }
        [HttpGet]
        public ActionResult StatePersistence() {
            return View();
        }
        [HttpGet]
        public ActionResult ChartIntegration() {
            return View();
        }
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
        [HttpGet]
        public ActionResult Customization() {
            return View();
        }
        [HttpGet]
        public ActionResult RemoteVirtualScrolling() {
            return View();
        }
        [HttpGet]
        public ActionResult Filtering() {
            return View();
        }
        [HttpGet]
        public ActionResult WebAPIService() {
            return View();
        }

        [HttpGet]
        public ActionResult ExcelJSOverview() {
            return View();
        }

        [HttpGet]
        public ActionResult ExcelJSCellCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult ExcelJsHeaderAndFooter() {
            return View();
        }
    }
}
