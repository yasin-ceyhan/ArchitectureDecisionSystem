
namespace ArchitectureDecisionSystem.Models
{
    public class DecisionHistory
    {
        public int Id { get; set; }

        // Ana mimari karar
        public int ArchitectureDecisionId { get; set; }
        public ArchitectureDecision ArchitectureDecision { get; set; } = new ArchitectureDecision();

        // Önceki karar
        public int PreviousDecisionOptionId { get; set; }
        public DecisionOption PreviousDecisionOption { get; set; } = new DecisionOption();

        // Önceki kararın değişiklik anındaki açıklaması
        public string? PreviousDescription { get; set; }

        // Yeni karar
        public int NewDecisionOptionId { get; set; }
        public DecisionOption NewDecisionOption { get; set; } = new DecisionOption();

        // Yeni kararın değişiklik anındaki açıklaması
        public string? NewDescription { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.Now;
    }
}
