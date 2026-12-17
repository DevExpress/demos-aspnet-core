using System.Collections.Generic;
using DevExtreme.NETCore.Demos.Models.TreeList;

namespace DevExtreme.NETCore.Demos.ViewModels {
    public class KanbanViewModel {
        public IEnumerable<string> Statuses { get; set; }
        public IEnumerable<EmployeeTask> Tasks { get; set; }
        public IEnumerable<TaskEmployee> Employees { get; set; }
    }
}
