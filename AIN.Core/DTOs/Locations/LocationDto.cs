using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIN.Core.DTOs.Locations
{
    public class LocationDto
    {
        public Guid Id { get; set; } 
        public required string Town { get; set; } 
        public required string City { get; set; } 
        public required string Street { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
