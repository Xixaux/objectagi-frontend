using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IntelligenceAnalytics.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IntelligenceAnalytics.Data;
using System;

namespace IntelligenceAnalytics.Controllers
{
    [ApiController]
    [Route("api/live/analytics-dashboard")]
    [EnableCors("AllowFrontend")]
    public class IntelligenceAnalyticsController : ControllerBase
    {
        private readonly ApplicationDbContextAge _ageContext;
        private readonly ApplicationDbContextConversions _conversionsContext;
        private readonly ApplicationDbContextFeaturesWidgetData _featuresContext;
        private readonly ApplicationDbContextGender _genderContext;
        private readonly ApplicationDbContextGithubIssueDailySeries _githubIssueSeriesContext;
        private readonly ApplicationDbContextImpressions _impressionsContext;
        private readonly ApplicationDbContextIssuesWidgetData _issuesContext;
        private readonly ApplicationDbContextLanguage _languageContext;
        private readonly ApplicationDbContextNewVsReturning _newVsReturningContext;
        private readonly ApplicationDbContextOverdueWidgetData _overdueContext;
        private readonly ApplicationDbContextVisitorsVsPageViewsConfig _visitorsVsPageViewsContext;
        private readonly ApplicationDbContextVisits _visitsContext;
        private readonly ApplicationDbContextSummaryWidgetMetrics _summaryContext;

        public IntelligenceAnalyticsController(
            ApplicationDbContextAge ageContext,
            ApplicationDbContextConversions conversionsContext,
            ApplicationDbContextFeaturesWidgetData featuresContext,
            ApplicationDbContextGender genderContext,
            ApplicationDbContextGithubIssueDailySeries githubIssueSeriesContext,
            ApplicationDbContextImpressions impressionsContext,
            ApplicationDbContextIssuesWidgetData issuesContext,
            ApplicationDbContextLanguage languageContext,
            ApplicationDbContextNewVsReturning newVsReturningContext,
            ApplicationDbContextOverdueWidgetData overdueContext,
            ApplicationDbContextVisitorsVsPageViewsConfig visitorsVsPageViewsContext,
            ApplicationDbContextVisits visitsContext,
            ApplicationDbContextSummaryWidgetMetrics summaryContext)
        {
            _ageContext = ageContext;
            _conversionsContext = conversionsContext;
            _featuresContext = featuresContext;
            _genderContext = genderContext;
            _githubIssueSeriesContext = githubIssueSeriesContext;
            _impressionsContext = impressionsContext;
            _issuesContext = issuesContext;
            _languageContext = languageContext;
            _newVsReturningContext = newVsReturningContext;
            _overdueContext = overdueContext;
            _visitorsVsPageViewsContext = visitorsVsPageViewsContext;
            _visitsContext = visitsContext;
            _summaryContext = summaryContext;
        }

        [HttpGet("widgets")]
        public async Task<IActionResult> GetWidgets()
        {
            try
            {
                var ageData = await _ageContext.Ages.ToListAsync();
                var genderData = await _genderContext.Genders.ToListAsync();
                var languageData = await _languageContext.Languages.ToListAsync();
                var newVsReturningData = await _newVsReturningContext.NewVsReturning.ToListAsync();
                var conversionsData = await _conversionsContext.ConversionsWidgets.ToListAsync();
                var impressionsData = await _impressionsContext.Impressions.ToListAsync();
                var visitsData = await _visitsContext.Visits.ToListAsync();
                var visitorsVsPageViewsData = await _visitorsVsPageViewsContext.VisitorsVsPageViewsConfig.ToListAsync();
                var featuresData = await _featuresContext.Features.ToListAsync();
                var issuesData = await _issuesContext.Issues.ToListAsync();
                var overdueData = await _overdueContext.Overdue.ToListAsync();

                var githubIssueSeriesData = await _githubIssueSeriesContext.GithubIssueDailySeries
                                                                    .OrderBy(x => x.RecordDate) 
                                                                    .ToListAsync();
                
                var summaryConfig = await _summaryContext.SummaryWidgetConfigs.FirstOrDefaultAsync(c => c.WidgetName == "summary");
                var summaryMetrics = summaryConfig != null
                    ? await _summaryContext.SummaryWidgetMetrics.Where(m => m.WidgetConfigId == summaryConfig.WidgetId).ToListAsync()
                    : new List<SummaryWidgetMetrics>();
                
                // Grouping Logic for the GitHub Trend Chart
                var seriesDictionary = githubIssueSeriesData.Any()
                    ? githubIssueSeriesData
                        .GroupBy(g => g.TimeRangeKey?.ToLower() ?? "day")
                        .ToDictionary(
                            g => g.Key,
                            g => (object)new[] { new { name = g.FirstOrDefault()?.SeriesName ?? "Daily Issues", data = g.Select(x => x.IssueCount).ToList() } },
                            StringComparer.OrdinalIgnoreCase
                        )
                    : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                var labelsDictionary = githubIssueSeriesData.Any()
                    ? githubIssueSeriesData
                        .GroupBy(g => g.TimeRangeKey?.ToLower() ?? "day")
                        .ToDictionary(
                            g => g.Key,
                            g => g.OrderBy(x => x.RecordDate).Select(x => x.DayLabel ?? "").ToList(),
                            StringComparer.OrdinalIgnoreCase
                        )
                    : new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

                var result = new Dictionary<string, object>
                {
                    ["age"] = new { series = ageData.Select(a => a.PercentageValue).ToList(), labels = ageData.Select(a => a.SegmentLabel).ToList(), uniqueVisitors = ageData.Sum(a => a.UniqueVisitors) },
                    ["gender"] = new { series = genderData.Select(g => g.PercentageValue).ToList(), labels = genderData.Select(g => g.SegmentLabel).ToList(), uniqueVisitors = genderData.Sum(g => g.UniqueVisitors) },
                    ["language"] = new { series = languageData.Select(l => l.PercentageValue).ToList(), labels = languageData.Select(l => l.SegmentLabel).ToList(), uniqueVisitors = languageData.Sum(l => l.UniqueVisitors) },
                    ["newVsReturning"] = new { series = newVsReturningData.Select(n => n.PercentageValue).ToList(), labels = newVsReturningData.Select(n => n.SegmentLabel).ToList(), uniqueVisitors = newVsReturningData.Sum(n => n.UniqueVisitors) },
                    ["conversions"] = new { series = conversionsData.Select(c => c.ConversionCount).ToList(), labels = conversionsData.Select(c => c.TimePeriodLabel).ToList(), amount = conversionsData.Sum(c => c.SummaryAmount) },
                    ["impressions"] = new { series = impressionsData.Select(i => i.ImpressionCount).ToList(), labels = impressionsData.Select(i => i.TimePeriodLabel).ToList(), amount = impressionsData.Sum(i => i.SummaryAmount) },
                    ["visits"] = new { series = visitsData.Select(v => v.VisitCount).ToList(), labels = visitsData.Select(v => v.TimePeriodLabel).ToList(), amount = visitsData.Sum(v => v.SummaryAmount) },
                    ["visitorsVsPageViews"] = new
                    {
                        series = new[] { new { name = "VisitorsVsPageViews", data = visitorsVsPageViewsData.Select(v => v.OverallScore).ToList() } },
                        averageRatio = visitorsVsPageViewsData.Any() ? visitorsVsPageViewsData.Average(v => v.AverageRatio) : 0,
                        overallScore = visitorsVsPageViewsData.Any() ? visitorsVsPageViewsData.Average(v => v.OverallScore) : 0
                    },
                    ["features"] = new
                    {
                        data = new { 
                            count = featuresData.Sum(f => f.DataCount), 
                            name = featuresData.FirstOrDefault()?.DataName ?? "Features",
                            extra = new { name = featuresData.FirstOrDefault()?.ExtraName ?? "Extra", count = featuresData.Sum(f => f.ExtraCount) }
                        },
                        title = featuresData.FirstOrDefault()?.Title ?? "Features"
                    },
                    ["issues"] = new
                    {
                        data = new { 
                            count = issuesData.Sum(i => i.DataCount), 
                            name = issuesData.FirstOrDefault()?.DataName ?? "Issues",
                            extra = new { name = issuesData.FirstOrDefault()?.ExtraName ?? "Extra", count = issuesData.Sum(i => i.ExtraCount) }
                        },
                        title = issuesData.FirstOrDefault()?.Title ?? "Issues"
                    },
                    ["overdue"] = new
                    {
                        data = new { 
                            count = overdueData.Sum(o => o.DataCount), 
                            name = overdueData.FirstOrDefault()?.DataName ?? "Overdue",
                            extra = new { name = overdueData.FirstOrDefault()?.ExtraName ?? "Extra", count = overdueData.Sum(o => o.ExtraCount) }
                        },
                        title = overdueData.FirstOrDefault()?.Title ?? "Overdue"
                    },
                    ["githubIssues"] = new
                    {
                        series = seriesDictionary,
                        labels = labelsDictionary
                    }
                };

                if (summaryConfig != null && summaryMetrics.Any())
                {
                    result["summary"] = new
                    {
                        ranges = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { 
                            { "DY", summaryConfig.RangeLabelDY ?? "Day" }, 
                            { "DT", summaryConfig.RangeLabelDT ?? "Total" }, 
                            { "DTM", summaryConfig.RangeLabelDTM ?? "Month" } 
                        },
                        currentRange = summaryConfig.CurrentRange,
                        data = new { 
                            name = summaryConfig.DataName, 
                            count = summaryMetrics.ToDictionary(m => m.RangeKey, m => (object)m.DataCount),
                            extra = new { 
                                name = summaryConfig.ExtraName, 
                                count = summaryMetrics.ToDictionary(m => m.RangeKey, m => (object)(m.ExtraCount ?? "-")) 
                            }
                        },
                        detail = summaryConfig.DetailText
                    };
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }
    }
}