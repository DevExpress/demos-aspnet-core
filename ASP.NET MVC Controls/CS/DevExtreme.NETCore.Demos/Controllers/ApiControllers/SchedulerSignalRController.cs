using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using DevExpress.Data.Utils;
using DevExpress.Utils.Serializing.Helpers;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Hubs;
using DevExtreme.NETCore.Demos.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;

namespace DevExtreme.NETCore.Demos.Controllers.ApiControllers {

    [Route("api/[controller]")]
    public class SchedulerSignalRController : Controller {
        InMemoryAppointmentsDataContext _data;
        private static readonly NonCryptographicRandom random = NonCryptographicRandom.System;
        private IHubContext<SchedulerSignalRHub> hubContext;

        public SchedulerSignalRController(IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache, IHubContext<SchedulerSignalRHub> hubcontext) {
            _data = new InMemoryAppointmentsDataContext(httpContextAccessor, memoryCache);
            hubContext = hubcontext;
        }

        [HttpGet]
        public object Get(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(_data.Appointments, loadOptions);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Post(string values) {
            var newAppointment = new Appointment();
            JsonPopulateObjectExtensions.PopulateObject(values, newAppointment);

            if(!TryValidateModel(newAppointment))
                return BadRequest(ModelState.GetFullErrorMessage());

            _data.Appointments.Add(newAppointment);
            _data.SaveChanges();

            var groupName = GetGroupName();
            if(groupName != null) {
                hubContext.Clients.Group(GetGroupName()).SendAsync("insert", newAppointment);
            }

            return Ok();
        }

        [HttpPut]
        [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "Requested from another site (DevExtreme JS demos)")]
        public IActionResult Put(int key, string values) {
            var appointment = _data.Appointments.First(a => a.AppointmentId == key);
            JsonPopulateObjectExtensions.PopulateObject(values, appointment);

            if(!TryValidateModel(appointment))
                return BadRequest(ModelState.GetFullErrorMessage());

            _data.SaveChanges();

            var groupName = GetGroupName();
            if(groupName != null) {
                hubContext.Clients.Group(GetGroupName()).SendAsync("update", key, appointment);
            }

            return Ok();
        }

        [HttpDelete]
        [SuppressMessage("Security", "CA5391:Use antiforgery tokens in ASP.NET Core MVC controllers", Justification = "Requested from another site (DevExtreme JS demos)")]
        public void Delete(int key) {
            var appointment = _data.Appointments.First(a => a.AppointmentId == key);
            _data.Appointments.Remove(appointment);
            _data.SaveChanges();

            var groupName = GetGroupName();
            if(groupName != null) {
                hubContext.Clients.Group(GetGroupName()).SendAsync("remove", key);
            }
        }

        string GetGroupName() {
            HttpContext.Request.Cookies.TryGetValue(SchedulerSignalRHub.GroupIdKey, out var cookie);
            return cookie ?? "0";
        }
    }
}
