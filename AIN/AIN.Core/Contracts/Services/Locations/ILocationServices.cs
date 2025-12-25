using AIN.Core.DTOs.Locations;
using AIN.Core.Entities.Reports;

namespace AIN.Core.Contracts.Services.Locations
{
    public interface ILocationServices
    {
        Task<LocationDto> AddLocationAsync(LocationDto locationDto, Report report);
        Task<LocationDto?> GetLocationByReportId(Guid? reportId);
        
    }
}
