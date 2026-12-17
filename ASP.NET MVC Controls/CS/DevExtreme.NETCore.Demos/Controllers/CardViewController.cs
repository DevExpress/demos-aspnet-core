using DevExtreme.NETCore.Demos.Models.CardView.ColumnChooser;
using DevExtreme.NETCore.Demos.Models.CardView.ColumnHeaderFilter;
using DevExtreme.NETCore.Demos.Models.CardView.ColumnReordering;
using DevExtreme.NETCore.Demos.Models.CardView.DataValidation;
using DevExtreme.NETCore.Demos.Models.CardView.FilterPanel;
using DevExtreme.NETCore.Demos.Models.CardView.Overview;
using DevExtreme.NETCore.Demos.Models.CardView.PopupEditing;
using DevExtreme.NETCore.Demos.Models.CardView.SearchPanel;
using DevExtreme.NETCore.Demos.Models.CardView.Selection;
using DevExtreme.NETCore.Demos.Models.CardView.SimpleArray;
using DevExtreme.NETCore.Demos.Models.CardView.Sorting;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class CardViewController : Controller {
        [HttpGet]
        public ActionResult CardTemplate() {
            return View(SampleData.Vehicles);
        }

        [HttpGet]
        public ActionResult ColumnChooser() {
            return View(ColumnChooserSampleData.Employees);
        }

        [HttpGet]
        public ActionResult ColumnHeaderFilter() {
            return View(ColumnHeaderFilterSampleData.Orders);
        }

        [HttpGet]
        public ActionResult ColumnReordering() {
            return View(ColumnReorderingSampleData.Orders);
        }

        [HttpGet]
        public ActionResult DataValidation() {
            return View(DataValidationSampleData.Employees);
        }

        [HttpGet]
        public ActionResult FieldTemplate() {
            return View(SampleData.CardViewTasks);
        }

        [HttpGet]
        public ActionResult FilterPanel() {
            return View(FilterPanelSampleData.Orders);
        }

        [HttpGet]
        public ActionResult Overview() {
            return View(OverviewSampleData.Employees);
        }

        [HttpGet]
        public ActionResult PopupEditing() {
            return View(PopupEditingSampleData.Employees);
        }

        [HttpGet]
        public ActionResult SearchPanel() {
            return View(SearchPanelSampleData.Tasks);
        }

        [HttpGet]
        public ActionResult Selection() {
            return View(SelectionSampleData.Employees);
        }

        [HttpGet]
        public ActionResult SimpleArray() {
            return View(SimpleArraySampleData.Customers);
        }

        [HttpGet]
        public ActionResult Sorting() {
            return View(SortingSampleData.Houses);
        }

        [HttpGet]
        public ActionResult WebAPIService() {
            return View();
        }
    }
}
