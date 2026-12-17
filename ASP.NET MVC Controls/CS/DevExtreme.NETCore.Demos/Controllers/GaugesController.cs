using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class GaugesController : Controller {
        [HttpGet]
        public ActionResult CircularGauge() {
            return View(SampleData.GaugeSeasonsData);
        }

        [HttpGet]
        public ActionResult LinearGauge() {
            return View(SampleData.GaugeCitiesData);
        }

        [HttpGet]
        public ActionResult BarGauge() {
            return View(SampleData.Colors);
        }

        [HttpGet]
        public ActionResult PaletteForRanges() {
            return View();
        }

        [HttpGet]
        public ActionResult ScaleMinorTicks() {
            return View();
        }

        [HttpGet]
        public ActionResult ScaleLabelFormatting() {
            return View();
        }

        [HttpGet]
        public ActionResult DifferentValueIndicatorTypes() {
            return View();
        }

        [HttpGet]
        public ActionResult DifferentSubvalueIndicatorTypes() {
            return View();
        }

        [HttpGet]
        public ActionResult Overview() {
            return View();
        }

        [HttpGet]
        public ActionResult SubvalueIndicatorTextFormatting() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomLayout() {
            return View();
        }

        [HttpGet]
        public ActionResult AnglesCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult GaugeTitleCustomized() {
            return View();
        }

        [HttpGet]
        public ActionResult GaugeTooltip() {
            return View();
        }

        [HttpGet]
        public ActionResult ValueIndicatorsAPI() {
            return View();
        }

        [HttpGet]
        public ActionResult LabelsCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult Palette() {
            return View();
        }

        [HttpGet]
        public ActionResult Tooltip() {
            return View();
        }
        [HttpGet]
        public ActionResult ScaleCustomTickInterval() {
            return View();
        }

        [HttpGet]
        public ActionResult ScaleCustomTickValues() {
            return View();
        }

        [HttpGet]
        public ActionResult DifferentValueIndicatorTypesLinearGauge() {
            return View();
        }

        [HttpGet]
        public ActionResult DifferentSubvalueIndicatorTypesLinearGauge() {
            return View();
        }

        [HttpGet]
        public ActionResult RangeBarBaseValue() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomLayoutLinearGauge() {
            return View();
        }

        [HttpGet]
        public ActionResult SubvalueIndicatorsRuntimeCustomization() {
            return View(SampleData.SubvalueIndicators);
        }

        [HttpGet]
        public ActionResult VariableNumberOfBars() {
            return View(SampleData.GaugeProducts);
        }
    }
}
