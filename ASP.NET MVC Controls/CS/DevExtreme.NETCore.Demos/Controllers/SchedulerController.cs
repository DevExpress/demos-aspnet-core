using DevExtreme.NETCore.Demos.Models.SampleData;
using DevExtreme.NETCore.Demos.Models.Scheduler.MultilevelGrouping;
using DevExtreme.NETCore.Demos.Models.Scheduler.ResolveTimeConflicts;
using DevExtreme.NETCore.Demos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class SchedulerController : Controller {
        [HttpGet]
        public ActionResult SimpleArray() {
            return View(SampleData.SimpleArrayAppointments);
        }

        [HttpGet]
        public ActionResult VirtualScrolling() {
            return View();
        }

        [HttpGet]
        public ActionResult Adaptability() {
            return View(new AdaptabilityAppointmentViewModel {
                Appointments = SampleData.AdaptabilityAppointments,
                Priorities = SampleData.PriorityResources
            });
        }

        [HttpGet]
        public ActionResult WebAPIService() {
            return View();
        }

        [HttpGet]
        public ActionResult Overview() {
            return View(SampleData.Workouts);
        }

        [HttpGet]
        public ActionResult BasicViews() {
            return View(SampleData.Appointments);
        }

        [HttpGet]
        public ActionResult Agenda() {
            return View(new SchedulerResourcesViewModel {
                Appointments = SampleData.AgendaTasks,
                Assignees = SampleData.AssigneeResources,
                Priorities = SampleData.PriorityResources
            });
        }

        [HttpGet]
        public ActionResult RecurringAppointments() {
            return View(new RecurringAppointmentsViewModel {
                Appointments = SampleData.RecurringAppointments,
                Resources = SampleData.RecurringAppointmentsResources
            });
        }

        [HttpGet]
        public ActionResult GroupingByResources() {
            return View(SampleData.Tasks);
        }

        [HttpGet]
        public ActionResult GroupByDate() {
            return View(SampleData.GroupByDateTasks);
        }

        [HttpGet]
        public ActionResult MultilevelGrouping() {
            return View(new MultilevelGroupingViewModel {
                Appointments = MultilevelGroupingData.Appointments,
                Assignees = MultilevelGroupingData.Assignees
            });
        }

        [HttpGet]
        public ActionResult Timelines() {
            return View(SampleData.TimelineTasks);
        }

        [HttpGet]
        public ActionResult GoogleCalendarIntegration() {
            return View();
        }

        [HttpGet]
        public ActionResult Templates() {
            return View(new SchedulerViewModel {
                CinemaData = SampleData.CinemaData,
                Movies = SampleData.Movies,
                Theatres = SampleData.Theatres
            });
        }

        [HttpGet]
        public ActionResult TimeZonesSupport() {
            return View(SampleData.Events);
        }

        [HttpGet]
        public ActionResult Resources() {
            return View(new SchedulerResourcesViewModel {
                Appointments = SampleData.AppointmentsWithResources,
                Assignees = SampleData.AssigneeResources,
                Rooms = SampleData.RoomResources,
                Priorities = SampleData.PriorityResources
            });
        }

        [HttpGet]
        public ActionResult Toolbar() {
            return View(new SchedulerResourcesViewModel {
                Appointments = SampleData.GetAppointmentsDuringTheMonth(),
                CurrentDate = SampleData.Get30DaysInFutureDate(),
                Assignees = SampleData.AssigneeResources,
            });
        }

        [HttpGet]
        public ActionResult Editing() {
            return View(SampleData.Appointments);
        }

        [HttpGet]
        public ActionResult CellTemplates() {
            return View(SampleData.AppointmentsWorkHours);
        }

        [HttpGet]
        public ActionResult DragAndDrop() {
            return View(SampleData.DragAndDropAppointments);
        }

        [HttpGet]
        public ActionResult IndividualViewsCustomization() {
            return View(SampleData.JobAppointments);
        }

        [HttpGet]
        public ActionResult CustomViewDuration() {
            return View(SampleData.IncreaseViewDurationAppointments);
        }

        [HttpGet]
        public ActionResult AppointmentCountPerCell() {
            return View(new LimitAppointmentCountPerCellModel {
                Appointments = SampleData.LimitAppointmentCountPerCellAppointments,
                Resources = SampleData.AdaptiveAppointmentsResources
            });
        }

        [HttpGet]
        public ActionResult CurrentTimeIndicator() {
            return View(new DynamicAppointmentsViewModel {
                Appointments = SampleData.DynamicAppointments,
                Resources = SampleData.DynamicAppointmentsResources
            });
        }

        [HttpGet]
        public ActionResult ContextMenu() {
            return View(new RecurringAppointmentsViewModel {
                Appointments = SampleData.RecurringAppointments,
                Resources = SampleData.RecurringAppointmentsResources,
            });
        }

        [HttpGet]
        public ActionResult SignalRService() {
            return View();
        }

        [HttpGet]
        public ActionResult AllDayPanelMode() {
            return View();
        }

        [HttpGet]
        public ActionResult WorkShifts() {
            return View(new WorkShiftsViewModel {
                Appointments = SampleData.WorkShiftsAppointments,
                WorkShifts = SampleData.WorkShifts
            });
        }

        [HttpGet]
        public ActionResult HiddenDays() {
            return View(SampleData.Appointments);
        }

        [HttpGet]
        public ActionResult CreateFromSelection() {
            return View(SampleData.CreateFromSelectionAppointments);
        }

        [HttpGet]
        public ActionResult ResolveTimeConflicts() {
            return View(new SchedulerResourcesViewModel {
                Appointments = ResolveTimeConflictsData.Appointments,
                Assignees = ResolveTimeConflictsData.AssigneeResources,
            });
        }
    }
}
