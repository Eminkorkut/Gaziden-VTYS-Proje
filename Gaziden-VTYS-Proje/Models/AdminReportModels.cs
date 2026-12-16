using System;
using System.Collections.Generic;
using Gaziden_VTYS_Proje.Models.Reports;

namespace Gaziden_VTYS_Proje.Models
{
    public sealed class AdminReportOverviewReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public ReportOverviewStats Stats { get; set; }

        public AdminReportOverviewReadResult()
        {
            Stats = new ReportOverviewStats();
        }
    }

    public sealed class AdminReportFilterOptionsReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public List<VehicleBrandModel> Brands { get; set; }
        public List<CityModel> Cities { get; set; }

        public AdminReportFilterOptionsReadResult()
        {
            Brands = new List<VehicleBrandModel>();
            Cities = new List<CityModel>();
        }
    }

    public sealed class AdminReportModelsByBrandReadResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public List<VehicleModelEntry> Models { get; set; }

        public AdminReportModelsByBrandReadResult()
        {
            Models = new List<VehicleModelEntry>();
        }
    }

    public sealed class AdminReportExecutionResult
    {
        public bool IsSuccess { get; set; }
        public bool SessionInvalidated { get; set; }
        public bool AccessDenied { get; set; }
        public string ErrorMessage { get; set; }
        public Guid SessionId { get; set; }
        public ReportResult Report { get; set; }
    }
}
