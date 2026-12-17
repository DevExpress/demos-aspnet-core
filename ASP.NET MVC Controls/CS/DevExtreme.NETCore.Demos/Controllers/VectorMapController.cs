using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class VectorMapController : Controller {
        [HttpGet]
        public ActionResult ColorsCustomization() {
            return View();
        }

        #region ZoomingAndCentering
        [HttpGet]
        public ActionResult ZoomingAndCentering() {
            return View();
        }

        [HttpGet]
        public object GetMarkersForZoommingAndCentering() {
            return SampleData.VectorMapMarkerData;
        }
        #endregion

        [HttpGet]
        public ActionResult Palette() {
            return View();
        }

        #region ImageMarkers
        [HttpGet]
        public ActionResult ImageMarkers() {
            return View();
        }

        [HttpGet]
        public object GetWeatherData() {
            return SampleData.WeatherData;
        }
        #endregion

        [HttpGet]
        public ActionResult CustomAnnotations() {
            return View(SampleData.StatesData);
        }

        #region BubbleMarkers
        [HttpGet]
        public ActionResult BubbleMarkers() {
            return View();
        }

        [HttpGet]
        public object GetBubbleMarkers() {
            return SampleData.BubbleMarkers;
        }
        #endregion

        #region PieMarkers
        [HttpGet]
        public ActionResult PieMarkers() {
            return View();
        }

        [HttpGet]
        public object GetPieMarkers() {
            return SampleData.PieMarkersData;
        }
        #endregion

        [HttpGet]
        public ActionResult DynamicViewport() {
            return View(SampleData.ViewportCoordinateData);
        }

        #region Legend
        [HttpGet]
        public ActionResult Legend() {
            return View();
        }

        [HttpGet]
        public object GetAreaWithLabelsAndTwoLegendsData() {
            return SampleData.AreaMarkers;
        }
        #endregion

        [HttpGet]
        public ActionResult TooltipsCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult Overview() {
            return View();
        }

        #region CustomProjection
        [HttpGet]
        public ActionResult CustomProjection() {
            return View();
        }

        [HttpGet]
        public object GetCoordLinesData() {
            return SampleData.GetCoordLinesData();
        }
        #endregion

        #region FloorPlan
        [HttpGet]
        public ActionResult FloorPlan() {
            return View();
        }

        [HttpGet]
        public object GetBuildingData() {
            return SampleData.BuildingData;
        }

        [HttpGet]
        public object GetRoomData() {
            return SampleData.RoomData;
        }
        #endregion

        #region MultipleLayers
        [HttpGet]
        public ActionResult MultipleLayers() {
            return View();
        }

        [HttpGet]
        public object GetStreamsData() {
            return SampleData.StreamsData;
        }
        #endregion


        #region CustomMapData
        [HttpGet]
        public ActionResult CustomMapData() {
            return View();
        }

        [HttpGet]
        public object GetPangaeaBorders() {
            return SampleData.PangaeaBorders;
        }

        [HttpGet]
        public object GetPangaeaContinents() {
            return SampleData.PangaeaContinents;
        }
        #endregion
    }
}
