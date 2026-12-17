using System.Text.Json;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class TreeViewController : Controller {
        #region HierarchicalDataStructure
        [HttpGet]
        public ActionResult HierarchicalDataStructure() {
            return View();
        }

        [HttpGet]
        public object GetHierarchicalData(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(TreeViewHierarchicalData.Products, loadOptions);
        }
        #endregion

        #region FlatDataStructure
        [HttpGet]
        public ActionResult FlatDataStructure() {
            return View();
        }

        [HttpGet]
        public object GetPlainData(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(TreeViewPlainData.Products, loadOptions);
        }
        #endregion

        #region ItemSelectionAndCustomization
        [HttpGet]
        public ActionResult ItemSelectionAndCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult Employees(DataSourceLoadOptions loadOptions) {
            var serializedEmployees = JsonSerializer.Serialize(DataSourceLoader.Load(TreeViewHierarchicalDataForSelection.Employees, loadOptions));
            return Content(serializedEmployees, "application/json");
        }

        #endregion

        [HttpGet]
        public ActionResult VirtualMode() {
            return View();
        }

        [HttpGet]
        public ActionResult LoadDataOnDemand() {
            return View();
        }

        #region TreeViewWithSearchBar
        [HttpGet]
        public ActionResult TreeViewWithSearchBar() {
            return View();
        }

        [HttpGet]
        public object GetHierarchicalDataForSearch(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(TreeViewHierarchicalDataForSearch.Products, loadOptions);
        }
        #endregion

        #region ContextMenuIntegration
        [HttpGet]
        public ActionResult ContextMenuIntegration() {
            return View();
        }

        [HttpGet]
        public object GetHierarchicalDataForContextMenu(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(TreeViewHierarchicalDataForContextMenu.Products, loadOptions);
        }
        #endregion


        #region DragAndDropPlainDataStructure
        [HttpGet]
        public ActionResult DragAndDropPlainDataStructure() {
            return View();
        }

        [HttpGet]
        public object GetPlainDataForDragAndDrop(DataSourceLoadOptions loadOptions) {
            return Content(JsonSerializer.Serialize(DataSourceLoader.Load(TreeViewPlainDataForDragAndDrop.FileSystemItems, loadOptions)), "application/json");
        }
        #endregion

        #region DragAndDropHierarchicalDataStructure
        [HttpGet]
        public ActionResult DragAndDropHierarchicalDataStructure() {
            return View();
        }

        [HttpGet]
        public object GetHierarchicalDataForDragAndDrop(DataSourceLoadOptions loadOptions) {
            return Content(JsonSerializer.Serialize(DataSourceLoader.Load(TreeViewHierarchicalDataForDragAndDrop.FileSystemItems, loadOptions)), "application/json");
        }
        #endregion
    }
}
