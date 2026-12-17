using System;
using System.Collections.Generic;
using System.Linq;
using DevExtreme.AspNet.Data;
using DevExtreme.AspNet.Mvc;
using DevExtreme.NETCore.Demos.Models;
using DevExtreme.NETCore.Demos.Models.SampleData;
using Microsoft.AspNetCore.Mvc;

namespace DevExtreme.NETCore.Demos.Controllers {
    public class ChartsController : Controller {
        [HttpGet]
        public ActionResult SimpleArray() {
            return View();
        }

        [HttpGet]
        public ActionResult AjaxRequest() {
            return View();
        }

        #region ClientSideDataProcessing
        [HttpGet]
        public ActionResult ClientSideDataProcessing() {
            return View();
        }

        [HttpGet]
        public object GetMonthWeatherData() {
            return SampleData.MonthWeather;
        }
        #endregion

        [HttpGet]
        public ActionResult ServerSideDataProcessing() {
            return View(SampleData.MonthNames);
        }

        [HttpGet]
        public ActionResult SignalRService() {
            return View();
        }

        [HttpGet]
        public ActionResult LoadDataOnDemand() {
            return View();
        }

        [HttpGet]
        public ActionResult StandardBar() {
            return View();
        }

        [HttpGet]
        public ActionResult Timeline() {
            return View();
        }

        [HttpGet]
        public ActionResult SideBySideBar() {
            return View();
        }

        [HttpGet]
        public ActionResult StackedBar() {
            return View();
        }

        [HttpGet]
        public ActionResult FullStackedBar() {
            return View();
        }

        [HttpGet]
        public ActionResult SideBySideStackedBar() {
            return View();
        }

        [HttpGet]
        public ActionResult SideBySideFullStackedBar() {
            return View();
        }

        [HttpGet]
        public ActionResult AutoCalculatedBarWidth() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomBarWidth() {
            return View();
        }

        [HttpGet]
        public ActionResult LegendMarkersCustomization() {
            return View(SampleData.GetCustomLegendMarkersSampleData());
        }

        [HttpGet]
        public ActionResult DiscretePointsAggregation() {
            return View(SampleData.OilProductionByMonths);
        }

        [HttpGet]
        public ActionResult BarColorCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult Line() {
            return View();
        }

        [HttpGet]
        public ActionResult Spline() {
            return View();
        }

        [HttpGet]
        public ActionResult ScaleBreaks() {
            return View();
        }

        [HttpGet]
        public ActionResult BiDirectionalBarChart() {
            return View(SampleData.PopulationPyramidData);
        }

        [HttpGet]
        public ActionResult Scatter() {
            return View(SampleData.GetScatterData());
        }

        [HttpGet]
        public ActionResult AxisCustomPosition() {
            return View(SampleData.GetDataForCustomPosition());
        }

        [HttpGet]
        public ActionResult StepLine() {
            return View(SampleData.AustralianOlympicMedals);
        }

        [HttpGet]
        public ActionResult Bubble() {
            return View();
        }

        [HttpGet]
        public ActionResult Stock() {
            return View(SampleData.StockChartData);
        }

        [HttpGet]
        public ActionResult Candlestick() {
            return View(SampleData.FinancialData);
        }

        [HttpGet]
        public ActionResult Annotation() {
            return View(SampleData.AnnotationData);
        }

        [HttpGet]
        public ActionResult FunnelChart() {
            return View();
        }

        [HttpGet]
        public ActionResult Area() {
            return View();
        }

        [HttpGet]
        public ActionResult SplineArea() {
            return View();
        }

        [HttpGet]
        public ActionResult StepArea() {
            return View(SampleData.AustralianOlympicMedals);
        }

        [HttpGet]
        public ActionResult RangeBar() {
            return View();
        }

        [HttpGet]
        public ActionResult RangeArea() {
            return View();
        }

        [HttpGet]
        public ActionResult Palette() {
            return View();
        }

        [HttpGet]
        public ActionResult Pie() {
            return View();
        }

        [HttpGet]
        public ActionResult EqualSizePies() {
            return View();
        }

        [HttpGet]
        public ActionResult LabelCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult SmallValueGroups() {
            return View(SampleData.LanguagesPercentage);
        }

        [HttpGet]
        public ActionResult PieResolveLabelOverlap() {
            return View();
        }

        [HttpGet]
        public ActionResult PieWithMultipleSeries() {
            return View();
        }

        [HttpGet]
        public ActionResult PieAnnotations() {
            return View(SampleData.GetAnnotationsInfo());
        }

        [HttpGet]
        public ActionResult CustomFillStyles() {
            return View();
        }

        [HttpGet]
        public ActionResult Doughnut() {
            return View(SampleData.PopulationData);
        }

        [HttpGet]
        public ActionResult DoughnutSelection() {
            return View();
        }

        [HttpGet]
        public ActionResult DoughnutWithTopNSeries() {
            return View();
        }
        [HttpGet]
        public ActionResult CenterLabelCustomization() {
            return View(SampleData.DoughnutWithCustomLabelInCenterData);
        }

        [HttpGet]
        public ActionResult ZoomingAndScrolling() {
            return View(SampleData.PointsData);
        }

        [HttpGet]
        public ActionResult AreaSelectionZooming() {
            return View();
        }

        [HttpGet]
        public ActionResult ZoomingAndScrollingAPI() {
            return View(SampleData.PointsData);
        }

        [HttpGet]
        public ActionResult ResolveLabelOverlap() {
            return View();
        }

        [HttpGet]
        public ActionResult BarDrillDown() {
            return View();
        }

        [HttpGet]
        public ActionResult MultipleAxes() {
            return View();
        }

        [HttpGet]
        public ActionResult MultiplePanes() {
            return View();
        }

        [HttpGet]
        public ActionResult AxisLabelCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult Strips() {
            return View();
        }

        [HttpGet]
        public ActionResult HoverMode() {
            return View();
        }

        [HttpGet]
        public ActionResult SankeyChart() {
            return View();
        }

        [HttpGet]
        public ActionResult Selection() {
            return View();
        }

        [HttpGet]
        public ActionResult MultipleSeriesSelection() {
            return View();
        }

        [HttpGet]
        public ActionResult MultiplePointSelection() {
            return View();
        }

        [HttpGet]
        public ActionResult DynamicSeries() {
            return View(SampleData.OilProductionData);
        }

        [HttpGet]
        public ActionResult NullPointSupport() {
            return View();
        }

        [HttpGet]
        public ActionResult PointSelectionAPI() {
            return View();
        }

        [HttpGet]
        public ActionResult TooltipAPI() {
            return View(SampleData.PopulationData);
        }

        [HttpGet]
        public ActionResult TooltipCustomization() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomAnnotations() {
            return View();
        }

        [HttpGet]
        public ActionResult Crosshair() {
            return View();
        }

        [HttpGet]
        public ActionResult PointImage() {
            return View();
        }

        [HttpGet]
        public ActionResult CustomizePointsAndLabels() {
            return View();
        }

        [HttpGet]
        public ActionResult LogarithmicAxis() {
            return View();
        }

        #region PointsAggregationFinancialChart
        [HttpGet]
        public ActionResult PointsAggregationFinancialChart() {
            return View();
        }

        [HttpGet]
        public object GetStockPrices() {
            return SampleData.StockPrices;
        }
        #endregion

        #region PointsAggregation
        [HttpGet]
        public ActionResult PointsAggregation() {
            return View();
        }

        [HttpGet]
        public object GetWeatherIndicators() {
            return SampleData.WeatherIndicators;
        }
        #endregion

        [HttpGet]
        public ActionResult DiscreteAxisZoomingAndScrolling() {
            return View();
        }

        [HttpGet]
        public ActionResult ErrorBars() {
            return View();
        }

        [HttpGet]
        public ActionResult ExportAndPrintingAPI() {
            return View();
        }

        [HttpGet]
        public ActionResult ExportSeveralCharts() {
            return View();
        }

        [HttpGet]
        public ActionResult ExportCustomMarkup() {
            return View();
        }

        #region ParetoChart
        [HttpGet]
        public ActionResult ParetoChart() {
            return View();
        }
        [HttpGet]
        public ActionResult Overview() {
            return View();
        }

        [HttpGet]
        public IEnumerable<object> GetComplaintsData() {
            var dataSource = new List<object>();
            var sortedParetoData = SampleData.ParetoChartData.OrderByDescending(i => i.count);
            var totalCount = sortedParetoData.Sum(i => i.count);
            var cumulativeCount = 0;

            foreach(var item in sortedParetoData) {
                cumulativeCount += item.count;
                dataSource.Add(new {
                    item.complaint,
                    item.count,
                    cumulativePercentage = Math.Round((double)cumulativeCount * 100 / totalCount)
                });
            }

            return dataSource;
        }
        #endregion

        [HttpGet]
        public ActionResult ContinuousData() {
            return View();
        }

        [HttpGet]
        public ActionResult DiscreteData() {
            return View();
        }

        [HttpGet]
        public ActionResult SpiderWeb() {
            return View();
        }

        [HttpGet]
        public ActionResult WindRose() {
            return View(SampleData.WindRoseData);
        }

        [HttpGet]
        public ActionResult PeriodicData() {
            return View();
        }

        [HttpGet]
        public ActionResult InvertedChart() {
            return View();
        }

        [HttpGet]
        public ActionResult PolarChartAnnotations() {
            return View(SampleData.DiscreteScaleTemperatures);
        }

        [HttpGet]
        public ActionResult SimpleSparklines() {
            return View(SampleData.MonthlyPrices);
        }

        [HttpGet]
        public ActionResult AreaSparklines() {
            return View(SampleData.MonthlyPrices);
        }

        #region BarSparklines
        [HttpGet]
        public ActionResult BarSparklines() {
            return View();
        }

        [HttpGet]
        public object GetMonthlyPrices(DataSourceLoadOptions loadOptions) {
            return DataSourceLoader.Load(SampleData.MonthlyPrices, loadOptions);
        }
        #endregion

        [HttpGet]
        public ActionResult WinlossSparklines() {
            return View(SampleData.MonthlyPrices);
        }

        [HttpGet]
        public ActionResult SimpleBullets() {
            return View();
        }

        [HttpGet]
        public ActionResult HierarchicalDataStructure() {
            return View();
        }

        [HttpGet]
        public ActionResult FlatDataStructure() {
            return View();
        }

        [HttpGet]
        public ActionResult TilingAlgorithms() {
            return View();
        }

        [HttpGet]
        public ActionResult Colorization() {
            return View();
        }

        [HttpGet]
        public ActionResult DrillDown() {
            return View(SampleData.ContinentsPopulation);
        }

        [HttpGet]
        public ActionResult PyramidChart() {
            return View();
        }
        [HttpGet]
        public ActionResult LogarithmicVsLinearAxes() {
            return View();
        }

        [HttpGet]
        public ActionResult PolarChartZoomingAndScrollingAPI() {
            return View(SampleData.GetStochasticProcessResearchData());
        }
    }
}
