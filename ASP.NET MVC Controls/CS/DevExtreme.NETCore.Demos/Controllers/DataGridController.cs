using System.Linq;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.DataGrid;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class DataGridController : Controller {
        [HttpGet]
        public ActionResult SimpleArray() {
            return View(SampleData.SimpleArrayCustomers);
        }

        [HttpGet]
        public ActionResult AjaxRequest() {
            return View();
        }

        [HttpGet]
        public ActionResult WebAPIService() {
            return View();
        }

        [HttpGet]
        public ActionResult RecordPaging() {
            return View();
        }

        [HttpGet]
        public ActionResult VirtualScrolling() {
            return View();
        }

        [HttpGet]
        public ActionResult RemoteVirtualScrolling() {
            return View();
        }

        [HttpGet]
        public ActionResult HorizontalVirtualScrolling() {
            return View();
        }

        [HttpGet]
        public ActionResult InfiniteScrolling() {
            return View();
        }

        [HttpGet]
        public ActionResult RowEditing() {
            return View();
        }

        [HttpGet]
        public ActionResult BatchEditing() {
            return View();
        }

        [HttpGet]
        public ActionResult CellEditing() {
            return View();
        }

        [HttpGet]
        public ActionResult SignalRService() {
            return View();
        }

        [HttpGet]
        public ActionResult DataValidation() {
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
        public ActionResult CascadingLookups() {
            return View();
        }

        [HttpGet]
        public ActionResult RecordGrouping() {
            return View();
        }

        [HttpGet]
        public ActionResult RemoteGrouping() {
            return View();
        }

        [HttpGet]
        public ActionResult MultipleSorting() {
            return View();
        }

        [HttpGet]
        public ActionResult Filtering() {
            return View();
        }

        [HttpGet]
        public ActionResult FilterPanel() {
            return View(SampleData.OrdersWithCustomerInfo);
        }

        [HttpGet]
        public ActionResult ColumnHeaderFilter() {
            return View(SampleData.DataGridEmployees);
        }


        [HttpGet]
        public ActionResult FocusedRow() {
            return View(DataGridTasksSampleData.Tasks);
        }

        [HttpGet]
        public ActionResult FilteringAPI() {
            return View(DataGridTasksSampleData.Tasks);
        }

        [HttpGet]
        public ActionResult RowSelection() {
            return View(SampleData.DataGridEmployees.Take(5).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult MultipleRecordSelectionModes() {
            return View();
        }

        [HttpGet]
        public ActionResult MultipleRecordSelectionAPI() {
            return View(SampleData.DataGridEmployees.Take(10).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult DeferredSelection() {
            return View();
        }

        [HttpGet]
        public ActionResult ColumnReordering() {
            return View(SampleData.DataGridEmployees.Take(10).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult AutoPopulatedColumns() {
            return View();
        }

        [HttpGet]
        public ActionResult MultiRowHeadersBands() {
            return View(SampleData.CountriesPopulationAndGDP);
        }

        [HttpGet]
        public ActionResult ColumnResizing() {
            return View();
        }

        [HttpGet]
        public ActionResult FixedAndStickyColumns() {
            return View(SampleData.DataGridEmployees.Take(10).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult StatePersistence() {
            return View(SampleData.Orders);
        }

        [HttpGet]
        public ActionResult Appearance() {
            return View(SampleData.DataGridEmployees.Take(10).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult RightToLeftSupport() {
            return View(SampleData.EuropeanCountries);
        }

        [HttpGet]
        public ActionResult CommandColumnConfiguration() {
            return View();
        }

        [HttpGet]
        public ActionResult ColumnChooser() {
            return View(SampleData.DataGridEmployees.Take(10).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult Column() {
            return View(SampleData.DataGridEmployees.Take(9).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult Row() {
            return View(SampleData.DataGridEmployees.Take(9).ToList<Employee>());
        }

        [HttpGet]
        public ActionResult Cell() {
            return View(SampleData.IntradayData);
        }

        [HttpGet]
        public ActionResult Overview() {
            return View(SampleData.DataGridSales);
        }

        [HttpGet]
        public ActionResult GridSummaries() {
            return View();
        }

        [HttpGet]
        public ActionResult GroupSummaries() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomSummaries() {
            return View();
        }

        [HttpGet]
        public ActionResult MasterDetailView() {
            return View();
        }

        [HttpGet]
        public ActionResult MasterDetailAPI() {
            return View();
        }

        [HttpGet]
        public ActionResult AdvancedMasterDetailView() {
            return View();
        }

        [HttpGet]
        public ActionResult Toolbar() {
            return View(SampleData.Orders.Take(12).ToList<Order>());
        }

        [HttpGet]
        public ActionResult ExcelJSOverview() {
            return View(SampleData.DataGridEmployees.Take(10));
        }

        [HttpGet]
        public ActionResult ExcelJSExportImages() {
            return View();
        }

        [HttpGet]
        public ActionResult ExcelJSExportMultipleGrids() {
            return View(SampleData.DataGridProducts);
        }

        [HttpGet]
        public ActionResult ExcelJSCellCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult ExcelJSHeaderAndFooter() {
            return View(SampleData.CountriesPopulationAndGDP);
        }

        [HttpGet]
        public ActionResult PDFOverview() {
            return View();
        }

        [HttpGet]
        public ActionResult PDFCellCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult PDFHeaderAndFooter() {
            return View(SampleData.CountriesPopulationAndGDP);
        }

        [HttpGet]
        public ActionResult PDFExportImages() {
            return View();
        }

        [HttpGet]
        public ActionResult PDFExportMultipleGrids() {
            return View(SampleData.DataGridProducts);
        }

        [HttpGet]
        public ActionResult GridAdaptabilityOverview() {
            return View(SampleData.Orders);
        }

        [HttpGet]
        public ActionResult ColumnsHidingPriority() {
            return View(SampleData.Orders);
        }

        [HttpGet]
        public ActionResult CollaborativeEditing() {
            return View();
        }

        [HttpGet]
        public ActionResult RealTimeUpdates() {
            return View();
        }

        [HttpGet]
        public ActionResult RecalculateWhileEditing() {
            return View(SampleData.Orders.Where(o => o.ID != 14).ToList());
        }

        [HttpGet]
        public ActionResult RemoteCRUDOperations() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomizeKeyboardNavigation() {
            return View();
        }

        [HttpGet]
        public ActionResult KeyboardNavigation() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomEditors() {
            return View();
        }

        [HttpGet]
        public ActionResult LocalReordering() {
            return View();
        }

        [HttpGet]
        public ActionResult RemoteReordering() {
            return View();
        }

        [HttpGet]
        public ActionResult DnDBetweenGrids() {
            return View();
        }

        [HttpGet]
        public ActionResult BatchUpdateRequest() {
            return View();
        }

        [HttpGet]
        public ActionResult EditStateManagement() {
            return View();
        }

        [HttpGet]
        public ActionResult NewRecordPosition() {
            return View();
        }

        [HttpGet]
        public ActionResult AIColumns() {
            return View(SampleData.Vehicles);
        }

        [HttpGet]
        public ActionResult AIAssistant() {
            return View(SampleData.DataGridSales);
        }

        [HttpGet]
        public ActionResult SemanticSearch() {
            return View();
        }

        [HttpGet]
        public ActionResult AIPoweredDetailView() {
            return View(SampleData.Vehicles);
        }
    }
}
