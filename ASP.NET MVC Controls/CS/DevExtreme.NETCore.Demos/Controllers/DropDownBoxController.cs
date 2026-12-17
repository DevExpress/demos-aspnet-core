using System.Linq;
using DevExtreme.AspNet.Data;
using DevExtreme.NETCore.Demos.Models.SampleData;
using DevExtreme.NETCore.Demos.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class DropDownBoxController : Controller {
        [HttpGet]
        public ActionResult SingleSelection() {
            return View();
        }

        [HttpGet]
        public ActionResult MultipleSelection() {
            return View();
        }
    }
}
