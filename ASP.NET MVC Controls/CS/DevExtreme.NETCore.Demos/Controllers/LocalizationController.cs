using System.Linq;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class LocalizationController : Controller {
        #region UsingGlobalize
        [HttpGet]
        public ActionResult UsingGlobalize() {
            return View(SampleData.Payments);
        }
        [HttpGet]
        public ActionResult CldrData() {
            return new CldrDataScriptBuilder()
                .SetCldrPath("~/wwwroot/cldr-data")
                .UseLocales(new[] { "de", "ru" })
                .Build();
        }
        #endregion

        [HttpGet]
        public ActionResult UsingIntl() {
            return View(SampleData.Payments);
        }
    }
}
