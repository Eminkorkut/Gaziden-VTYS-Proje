using System.Collections.Generic;
using Gaziden_VTYS_Proje.Models;
using Gaziden_VTYS_Proje.Models.Reports;

namespace Gaziden_VTYS_Proje.Services.Reports
{
    /// <summary>
    /// Raporlama altyapısının veri kaynağından bağımsız sözleşmesidir.
    /// Mevcut aşamada InMemoryReportService tarafından uygulanır; ilerleyen aşamada PostgreSQL uygulamasına geçiş için temel oluşturur.
    /// </summary>
    public interface IReportService
    {
        string DataSourceName { get; }

        IReadOnlyList<ReportDefinition> GetReportDefinitions();

        ReportDefinition GetReportDefinition(ReportType reportType);

        ReportOverviewStats GetOverviewStats(SessionContext actingSession, out string errorMessage);

        ReportResult GenerateReport(SessionContext actingSession, ReportParameters parameters, out string errorMessage);
    }
}
