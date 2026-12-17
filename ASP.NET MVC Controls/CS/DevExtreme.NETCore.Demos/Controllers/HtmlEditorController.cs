using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class HtmlEditorController : Controller {
        [HttpGet]
        public IActionResult Overview() {
            return View();
        }

        [HttpGet]
        public IActionResult ToolbarCustomization() {
            return View();
        }

        [HttpGet]
        public IActionResult MarkdownSupport() {
            return View();
        }

        [HttpGet]
        public IActionResult Tables() {
            return View();
        }

        [HttpGet]
        public IActionResult Mentions() {
            return View(SampleData.EmployeeMentions);
        }

        [HttpGet]
        public ActionResult AITextEditing() {
            return View();
        }
    }
}
