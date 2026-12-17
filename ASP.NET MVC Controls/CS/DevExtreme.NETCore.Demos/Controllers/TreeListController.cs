using DevExtreme.NETCore.Demos.Models.SampleData;
using DevExtreme.NETCore.Demos.Models.TreeList.AIColumns;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class TreeListController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }
        [HttpGet]
        public ActionResult SimpleArrayPlainStructure() {
            return View();
        }
        [HttpGet]
        public ActionResult SimpleArrayHierarchicalStructure() {
            return View();
        }
        [HttpGet]
        public ActionResult LoadDataOnDemand() {
            return View();
        }
        [HttpGet]
        public ActionResult WebAPIService() {
            return View();
        }
        [HttpGet]
        public ActionResult MultipleSorting() {
            return View();
        }
        [HttpGet]
        public ActionResult RowEditing() {
            return View();
        }
        [HttpGet]
        public ActionResult CellEditing() {
            return View();
        }
        [HttpGet]
        public ActionResult BatchEditing() {
            return View();
        }
        [HttpGet]
        public ActionResult FormEditing() {
            return View();
        }
        [HttpGet]
        public ActionResult PopupEditing() {
            return View();
        }
        [HttpGet]
        public ActionResult FocusedRow() {
            return View();
        }
        [HttpGet]
        public ActionResult CustomizeKeyboardNavigation() {
            return View();
        }
        [HttpGet]
        public ActionResult ColumnChooser() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult Reordering() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult Resizing() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult FixedAndStickyColumns() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult Adaptability() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult SearchPanel() {
            return View();
        }
        [HttpGet]
        public ActionResult FilterRow() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult ColumnHeaderFilter() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult MultipleRowSelection() {
            return View();
        }
        [HttpGet]
        public ActionResult SingleRowSelection() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult StatePersistence() {
            return View();
        }
        [HttpGet]
        public ActionResult Paging() {
            return View();
        }
        [HttpGet]
        public ActionResult FilterPanel() {
            return View(SampleData.TreeListEmployees);
        }
        [HttpGet]
        public ActionResult FilterModes() {
            return View();
        }
        [HttpGet]
        public ActionResult KeyboardNavigation() {
            return View();
        }

        [HttpGet]
        public ActionResult LocalReordering() {
            return View();
        }

        [HttpGet]
        public ActionResult AIColumns() {
            return View(AIColumnsSampleData.Employees);
        }
    }
}
