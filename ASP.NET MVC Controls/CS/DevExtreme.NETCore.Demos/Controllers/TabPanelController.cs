using System.Text.Json;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class TabPanelController : Controller {
        #region Overview
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }

        [HttpGet]
        public ActionResult GetTabPanelItems(DataSourceLoadOptions loadOptions) {
            return Content(JsonSerializer.Serialize(DataSourceLoader.Load(TabPanelData.TabPanelItems, loadOptions)), "application/json");
        }
        #endregion

        #region Templates
        [HttpGet]
        public ActionResult Templates() {
            return View();
        }

        [HttpGet]
        public ActionResult GetCompanies(DataSourceLoadOptions loadOptions) {
            return Content(JsonSerializer.Serialize(DataSourceLoader.Load(TabPanelData.Companies, loadOptions)), "application/json");
        }
        #endregion

        [HttpGet]
        public ActionResult DragAndDrop() {
            return View(SampleData.DataGridEmployees);
        }
    }
}
