using AutoMapper;
using NZwalks.api.Models.Domain;
using NZwalks.api.Models.DTO;

namespace NZwalks.api.Mappings
{
    public class AutoMapperProfile:Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Region, RegionDTO>().ReverseMap();   
            CreateMap<Region,AddRegionRequestDto>().ReverseMap();
            CreateMap<Region,UpdateRegionRequsetDto>().ReverseMap();
            CreateMap<Walk,AddWalkRequestDto>().ReverseMap();
            CreateMap<Walk,WalkDto>().ReverseMap();
            CreateMap<difficultyDto,Difficulty>().ReverseMap();
            CreateMap<Walk, UpdateWalkRequestDto>().ReverseMap();

        }
    }
}