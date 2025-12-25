using AIN.Core.Contracts.Repository;
using AIN.Core.Contracts.Services.Locations;
using AIN.Core.DTOs.Locations;
using AIN.Core.Entities.Locations;
using AIN.Core.Entities.Reports;
using AIN.Core.Specification.LocationSpecs;
using AutoMapper;

namespace AIN.Application.Services.Locations
{
    public class LocationServices(IUnitOfWork _unitOfWork, IMapper _mapper) : ILocationServices
    {
        public async Task<LocationDto> AddLocationAsync(LocationDto locationDto, Report report)
        {
            if (report is null)
                throw new ArgumentNullException(nameof(report));

            var location = _mapper.Map<Location>(locationDto);

            location.Id = Guid.NewGuid();
            location.Report = report;

            await _unitOfWork.GetRepository<Location, Guid>().AddAsync(location);

            await _unitOfWork.CompleteAsync();

            return _mapper.Map<LocationDto>(location);

        }

        public async Task<LocationDto?> GetLocationByReportId(Guid? reportId)
        {
            if (reportId is null)
                return null;

            var spec = new LocationWithReportSpecs(reportId.Value);

            var location = await _unitOfWork.GetRepository<Location, Guid>().GetEntityWithSpecs(spec);

            if (location is null)
                return null;

            return _mapper.Map<LocationDto>(location);

        }

    }
}
