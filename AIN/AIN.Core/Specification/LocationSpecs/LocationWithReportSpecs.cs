using AIN.Core.Entities.Locations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.Specification.LocationSpecs
{
    public class LocationWithReportSpecs : BaseSpecification<Location, Guid>
    {
        public LocationWithReportSpecs(LocationSpecParams specParams)
            : base(P => (!specParams.ReportId.HasValue || P.ReportId == specParams.ReportId.Value))
        {
            ApplyInclude();
        }

        public LocationWithReportSpecs(Guid? id)
            : base(P => P.Id == id)
        {
            ApplyInclude();
        }

        private void ApplyInclude()
        {
            Include.Add(P => P.ReportId);
        }
    }
}
