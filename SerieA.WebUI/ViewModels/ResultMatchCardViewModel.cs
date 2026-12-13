namespace SerieA.WebUI.ViewModels
{
    public class ResultMatchCardViewModel
    {
        public int Id { get; set; }
        public int MatchId { get; set; }
        public int TeamId { get; set; }
        public string TeamName { get; set; } = string.Empty;
        public string PlayerName { get; set; } = string.Empty;
        public int Minute { get; set; }
        public int CardType { get; set; }
    }
}