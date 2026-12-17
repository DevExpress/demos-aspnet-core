using System.Linq;
using DevExtreme.AspNet.Data;
using DevExtreme.NETCore.Demos.Models.SampleData;
using DevExtreme.NETCore.Demos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class DropDownButtonController : Controller {
        [HttpGet]
        public ActionResult Overview() {
            return View(new DropDownButtonViewModel() {
                Colors = DropDownButtonData.Colors,
                Alignments = DropDownButtonData.Alignments,
                Downloads = DropDownButtonData.Downloads,
                ProfileSettings = DropDownButtonData.ProfileSettings,
                FontSizes = DropDownButtonData.FontSizes,
                LineHeights = DropDownButtonData.LineHeights
            });
        }
    }
}
