using System.Collections.Generic;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.SampleData;

namespace DevExtreme.NETCore.Demos.ViewModels {
    public class AdaptabilityAppointmentViewModel {
        public IEnumerable<AdaptabilityAppointment> Appointments { get; set; }
        public IEnumerable<PriorityResource> Priorities { get; set; }
    }
}
