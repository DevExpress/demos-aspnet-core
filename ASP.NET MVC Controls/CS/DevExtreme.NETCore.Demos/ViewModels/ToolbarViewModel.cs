using System.Collections.Generic;
using DevExtreme.NETCore.Demos.Models;

namespace DevExtreme.NETCore.Demos.ViewModels {
    public class ToolbarViewModel {
        public IEnumerable<SimpleData> FontFamilies { get; set; }
        public IEnumerable<SimpleData> Headings { get; set; }
        public IEnumerable<SimpleData> FontSizes { get; set; }
        public IEnumerable<SimpleData> LineHeights { get; set; }
    }
}
