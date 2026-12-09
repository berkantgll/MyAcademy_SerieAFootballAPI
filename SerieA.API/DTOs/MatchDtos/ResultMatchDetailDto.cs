using SerieA.API.DTOs.MatchCardDtos;
using SerieA.API.DTOs.MatchGoalDtos;
using SerieA.API.DTOs.SubstitutionDtos;

namespace SerieA.API.DTOs.MatchDtos
{
    public class ResultMatchDetailDto : ResultMatchDto
    {
        public List<ResultMatchGoalDto> Goals { get; set; } = new List<ResultMatchGoalDto>();

        public List<ResultMatchCardDto> Cards { get; set; } = new List<ResultMatchCardDto>();

        public List<ResultSubstitutionDto> Substitutions { get; set; }
        = new List<ResultSubstitutionDto>();
    }
}
