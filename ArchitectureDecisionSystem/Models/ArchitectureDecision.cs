
using System.ComponentModel.DataAnnotations;

namespace ArchitectureDecisionSystem.Models
{
    public class ArchitectureDecision
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Karar başlığı zorunludur.")]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Kategori seçimi zorunludur.")]
        public int CategoryId { get; set; }

        public Category Category { get; set; } = new Category();

        [Required(ErrorMessage = "Problem ve ihtiyaç alanı zorunludur.")]
        public string ProblemAndNeed { get; set; } = string.Empty;

        // Alınan kararın DecisionOption tablosundaki ID'si
        public int? SelectedDecisionId { get; set; }
        public DecisionOption? SelectedDecision { get; set; }

        // Alınan karar ve alternatiflerin tamamı
        public ICollection<DecisionOption> Options { get; set; }
            = new List<DecisionOption>();

        // Karar değişiklik geçmişi
        public ICollection<DecisionHistory> DecisionHistories { get; set; }
            = new List<DecisionHistory>();

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
