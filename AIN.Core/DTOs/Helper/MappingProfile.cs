using AIN.Core.DTOs.Identity;
using AIN.Core.DTOs.Identity.profile;
using AIN.Core.DTOs.Locations;
using AIN.Core.DTOs.LookUp;
using AIN.Core.Entities.Categories;
using AIN.Core.Entities.Identity;
using AIN.Core.Entities.TempUserStorage;
using AutoMapper;
using NetTopologySuite.Geometries;
using LocationEntity = AIN.Core.Entities.Locations.Location;


namespace AIN.Core.DTOs.Helper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {

             CreateMap<SubCategory, SubCategoryToReturnDto>()
              .ForMember(d => d.CategoryId, o => o.MapFrom<RequestCategoryIdResolver>())
              .ForMember(d => d.Category, o => o.MapFrom<RequestedCategoryNameResolver>());     
                  

            CreateMap<LocationEntity, LocationDto>()
               .ForMember(d => d.Longitude, o => o.MapFrom(s => s.Coordinates.X))
               .ForMember(d => d.Latitude, o => o.MapFrom(s => s.Coordinates.Y));
               

            CreateMap<LocationDto, LocationEntity>()
            .ForMember(d => d.Coordinates,o => o
            .MapFrom(s => new Point(s.Longitude, s.Latitude) { SRID = 4326 }));    // Spatial Reference System Identifier


            // Dto -> Entity
            CreateMap<SignUpStepOneDto, ApplicationUser>()
                .ForMember(d => d.IDCardFrontUrl, o => o.Ignore())           // handled separately
                .ForMember(d => d.IDCardBackUrl, o => o.Ignore())           // handled separately
                .ForMember(d => d.TrustPoints, o => o.Ignore())            // system default
                .ForMember(d => d.Badge, o => o.Ignore());                // system default

            // Entity -> UserDto 
            CreateMap<ApplicationUser, UserDto>();

            CreateMap<SignUpStepOneDto, TempUser>()
                 .ForMember(d => d.EmailVerified, o => o.MapFrom(s => false));

            CreateMap<TempUser, ApplicationUser>()
                 .ForMember(d => d.Id, o => o.Ignore()) 
                 .ForMember(d => d.UserName, o => o.MapFrom(src => src.UserName))
                 .ForMember(d => d.Email, o => o.MapFrom(src => src.Email))
                 .ForMember(d => d.PhoneNumber, o => o.MapFrom(src => src.PhoneNumber))
                 .ForMember(d => d.DisplayName, o => o.MapFrom(src => src.DisplayName));
                
            CreateMap<ApplicationUser, ProfileToReturnDto>()
                 .ForMember(d => d.Badge, o => o.MapFrom(src => src.Badge.ToString()))
                 .ForMember(P => P.ProfilePhotoUrl, O => O.MapFrom<ProfilePhotoUrlResolver>()); 

        }
    }
}
