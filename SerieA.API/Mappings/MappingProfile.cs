using AutoMapper;
using SerieA.API.DTOs.MatchCardDtos;
using SerieA.API.DTOs.MatchDtos;
using SerieA.API.DTOs.MatchGoalDtos;
using SerieA.API.DTOs.SubstitutionDtos;
using SerieA.API.DTOs.TeamDtos;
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

            CreateMap<Match, ResultMatchDetailDto>()
                .IncludeBase<Match, ResultMatchDto>();


            // MatchGoal Mappings
            CreateMap<CreateMatchGoalDto, MatchGoal>();
            CreateMap<UpdateMatchGoalDto, MatchGoal>();

            CreateMap<MatchGoal, ResultMatchGoalDto>()
                .ForMember(
                dest => dest.TeamName,
                opt => opt.MapFrom(src => src.Team.Name));

            // MatchCard Mappings
            CreateMap<CreateMatchCardDto, MatchCard>();
            CreateMap<UpdateMatchCardDto, MatchCard>();

            CreateMap<MatchCard, ResultMatchCardDto>()
                .ForMember(dest => dest.TeamName,
                    opt => opt.MapFrom(src => src.Team.Name));

            // Substitution Mappings
            CreateMap<CreateSubstitutionDto, Substitution>();
            CreateMap<UpdateSubstitutionDto, Substitution>();

            CreateMap<Substitution, ResultSubstitutionDto>()
                .ForMember(dest => dest.TeamName,
                    opt => opt.MapFrom(src => src.Team.Name));

        }
    }
}