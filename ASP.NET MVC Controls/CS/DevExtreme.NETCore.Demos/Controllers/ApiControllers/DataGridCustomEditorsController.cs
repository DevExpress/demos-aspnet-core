using System.Diagnostics.CodeAnalysis;
using System.Linq;
using DevExpress.Utils.Serializing.Helpers;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.DataGrid;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace DevExtreme.NETCore.Demos.Controllers.ApiControllers {
    [Route("api/[controller]/[action]")]
    public class DataGridCustomEditorsController : Controller {
        InMemoryTasksDataContext _context;

        public DataGridCustomEditorsController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) {
            _context = new InMemoryTasksDataContext(httpContextAccessor, memoryCache);
        }

        [HttpGet]
        public object Tasks(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(_context.Tasks, loadOptions);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult InsertTask(string values) {
            var newTask = new CustomEditorsTask();
            JsonPopulateObjectExtensions.PopulateObject(values, newTask);

            if(!TryValidateModel(newTask))
                return BadRequest(ModelState.GetFullErrorMessage());

            _context.Tasks.Add(newTask);
            _context.SaveChanges();

            return Ok(newTask);
        }

        [HttpPut]
        [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "Requested from another site (DevExtreme JS demos)")]
        public IActionResult UpdateTask(int key, string values) {
            var order = _context.Tasks.First(o => o.ID == key);
            JsonPopulateObjectExtensions.PopulateObject(values, order);

            if(!TryValidateModel(order))
                return BadRequest(ModelState.GetFullErrorMessage());

            _context.SaveChanges();

            return Ok(order);
        }
        // additional actions

        [HttpGet]
        public object Employees(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(SampleData.CustomEditorsEmployees, loadOptions);
        }
    }
}
