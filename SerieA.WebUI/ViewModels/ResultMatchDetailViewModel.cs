namespace SerieA.WebUI.ViewModels
{
    public class ResultMatchDetailViewModel : ResultMatchViewModel
    {
        public List<ResultMatchGoalViewModel> Goals { get; set; }
            = new List<ResultMatchGoalViewModel>();

        public List<ResultMatchCardViewModel> Cards { get; set; }
            = new List<ResultMatchCardViewModel>();

        public List<ResultSubstitutionViewModel> Substitutions { get; set; }
            = new List<ResultSubstitutionViewModel>();
    }
}