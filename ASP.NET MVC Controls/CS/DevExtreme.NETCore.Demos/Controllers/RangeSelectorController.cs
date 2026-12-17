using System.Linq;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class RangeSelectorController : Controller {
        [HttpGet]
        public ActionResult NumericScaleLightweight() {
            return View();
        }
        [HttpGet]
        public ActionResult NumericScale() {
            return View(SampleData.NumericScaleProducts);
        }
        [HttpGet]
        public ActionResult DateTimeScaleLightweight() {
            return View();
        }
        [HttpGet]
        public ActionResult DateTimeScale() {
            return View(SampleData.DateTimeScaleTemperatures);
        }
        [HttpGet]
        public ActionResult LogarithmicScale() {
            return View();
        }
        [HttpGet]
        public ActionResult DiscreteScale() {
            return View(SampleData.CopperProductionData);
        }
        [HttpGet]
        public ActionResult CustomFormatting() {
            return View();
        }
        [HttpGet]
        public ActionResult Calculation() {
            return View();
        }
        [HttpGet]
        public ActionResult Filter() {
            return View(SampleData.SelectedEmployees);
        }
        [HttpGet]
        public ActionResult BackgroundImage() {
            return View();
        }
        [HttpGet]
        public ActionResult EmbeddedChart() {
            return View(SampleData.CostsAndRevenues);
        }
        [HttpGet]
        public ActionResult EmbeddedChartCustomized() {
            return View(SampleData.CpuPoints);
        }
        [HttpGet]
        public ActionResult EmbeddedChartSeriesTemplate() {
            return View(SampleData.OilProductionData.Where(e => new[] { "USA", "Saudi Arabia", "Mexico" }.Contains(e.Country)));
        }
    }
}
