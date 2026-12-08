using AutoMapper;
using SerieA.API.DTOs.TeamDtos;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.Entities;

namespace SerieA.API.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Team Mappings
            CreateMap<Team, ResultTeamDto>();
            CreateMap<CreateTeamDto, Team>();
            CreateMap<UpdateTeamDto, Team>();

            // Match Mappings
            CreateMap<CreateMatchDto, Match>();
            CreateMap<UpdateMatchDto, Match>();

            CreateMap<Match, ResultMatchDto>()
                .ForMember(dest => dest.HomeTeamName,
                    opt => opt.MapFrom(src => src.HomeTeam.Name))
                .ForMember(dest => dest.HomeTeamLogoUrl,
                    opt => opt.MapFrom(src => src.HomeTeam.LogoUrl))
                .ForMember(dest => dest.AwayTeamName,
                    opt => opt.MapFrom(src => src.AwayTeam.Name))
                .ForMember(dest => dest.AwayTeamLogoUrl,
                    opt => opt.MapFrom(src => src.AwayTeam.LogoUrl));
        }
    }
}