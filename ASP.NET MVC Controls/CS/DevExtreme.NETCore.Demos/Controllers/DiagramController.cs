using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class DiagramController : Controller {
        [HttpGet]
        public IActionResult Overview() {
            return View();
        }
        [HttpGet]
        public IActionResult NodesAndEdgesArrays() {
            return View(new FlowData { Nodes = SampleData.FlowNodes, Edges = SampleData.FlowEdges });
        }
        [HttpGet]
        public IActionResult NodesArrayHierarchicalStructure() {
            return View(SampleData.OrgItemsHierarchy);
        }
        [HttpGet]
        public IActionResult NodesArrayPlainStructure() {
            return View(SampleData.OrgItemsPlain);
        }
        [HttpGet]
        public IActionResult AdvancedDataBinding() {
            return View(new OrgData { Items = SampleData.OrgItemsAdvanced, Links = SampleData.OrgLinksAdvanced });
        }
        [HttpGet]
        public IActionResult WebAPIService() {
            return View();
        }
        [HttpGet]
        public IActionResult ImagesInShapes() {
            return View(new OrgData { Items = SampleData.OrgItemsWidthImage, Links = SampleData.OrgLinksWithImage });
        }
        [HttpGet]
        public IActionResult Containers() {
            return View();
        }
        [HttpGet]
        public IActionResult CustomShapesWithIcons() {
            return View();
        }
        [HttpGet]
        public IActionResult CustomShapesWithTexts() {
            return View(SampleData.OrgItemsPlain);
        }
        [HttpGet]
        public IActionResult CustomShapesWithTemplates() {
            return View(SampleData.OrgItemsPlain);
        }
        [HttpGet]
        public ActionResult CustomShapesWithTemplatesWithEditing() {
            return View(SampleData.OrgItemsPlain);
        }
        [HttpGet]
        public IActionResult ReadOnly() {
            return View();
        }
        [HttpGet]
        public IActionResult SimpleView() {
            return View(SampleData.OrgItemsPlain);
        }
        [HttpGet]
        public IActionResult ItemSelection() {
            return View(SampleData.OrgItemsPlain);
        }
        [HttpGet]
        public IActionResult OperationRestrictions() {
            return View(SampleData.OrgItemsRestrictions);
        }
        [HttpGet]
        public IActionResult UICustomization() {
            return View();
        }
        [HttpGet]
        public IActionResult Adaptability() {
            return View();
        }
    }
}
