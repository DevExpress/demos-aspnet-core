using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using DevExpress.Utils.Serializing.Helpers;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Models.DataGrid;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace DevExtreme.NETCore.Demos.Controllers.ApiControllers {

    [Route("api/[controller]")]
    public class DataGridEmployeesValidationController : Controller {
        InMemoryEmployeesValidationDataContext _data;

        public DataGridEmployeesValidationController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) {
            _data = new InMemoryEmployeesValidationDataContext(httpContextAccessor, memoryCache);
        }

        [HttpGet]
        public object Get(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(_data.Employees, loadOptions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Post(string values) {
            var newEmployee = new EmployeeValidation();
            JsonPopulateObjectExtensions.PopulateObject(values, newEmployee);

            if(!TryValidateModel(newEmployee))
                return BadRequest(ModelState.GetFullErrorMessage());

            _data.Employees.Add(newEmployee);
            _data.SaveChanges();

            return Ok();
        }

        [HttpPut]
        [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "Requested from another site (DevExtreme JS demos)")]
        public IActionResult Put(int key, string values) {
            var employee = _data.Employees.First(a => a.ID == key);
            JsonPopulateObjectExtensions.PopulateObject(values, employee);

            if(!TryValidateModel(employee))
                return BadRequest(ModelState.GetFullErrorMessage());

            _data.SaveChanges();

            return Ok();
        }

        [HttpDelete]
        [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "Requested from another site (DevExtreme JS demos)")]
        public void Delete(int key) {
            var employee = _data.Employees.First(a => a.ID == key);
            _data.Employees.Remove(employee);
            _data.SaveChanges();
        }
    }
}
