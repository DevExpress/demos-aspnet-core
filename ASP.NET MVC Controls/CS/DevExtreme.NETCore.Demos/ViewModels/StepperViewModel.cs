using System;
using DevExtreme.NETCore.Demos.Models;

namespace DevExtreme.NETCore.Demos.ViewModels {
    public class StepViewModel {
        public string Label { get; set; }
        public string Hint { get; set; }
        public string Icon { get; set; }
        public bool Optional { get; set; }
    }

    public class StepperFormViewModel {
        public StepViewModel[] Steps { get; set; }
    }
}
