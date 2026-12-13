
using System.ComponentModel.DataAnnotations;

namespace ArchitectureDecisionSystem.Models
{
    public class DecisionOption
    {
        public int Id { get; set; }

        // Hangi ana karara ait?
        public int ArchitectureDecisionId { get; set; }

        public ArchitectureDecision ArchitectureDecision { get; set; } = new ArchitectureDecision();

        [Required(ErrorMessage = "Karar adı zorunludur.")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        // Karar ilk oluşturulduğunda girilen açıklama
        public string? InitialDescription { get; set; }

        // Kararın en son güncel açıklaması
        public string? CurrentDescription { get; set; }
    }
}
