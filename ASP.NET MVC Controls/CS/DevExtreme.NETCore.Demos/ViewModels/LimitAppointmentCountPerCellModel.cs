using System.Collections.Generic;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.SampleData;

namespace DevExtreme.NETCore.Demos.ViewModels {
    public class LimitAppointmentCountPerCellModel {
        public IEnumerable<AdaptiveAppointment> Appointments { get; set; }

        public IEnumerable<AdaptiveAppointmentsResource> Resources { get; set; }
    }
}
