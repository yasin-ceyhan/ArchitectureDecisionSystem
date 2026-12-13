using System.ComponentModel.DataAnnotations;

namespace ArchitectureDecisionSystem.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Kategori adı zorunludur.")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public ICollection<ArchitectureDecision> ArchitectureDecisions { get; set; } = new List<ArchitectureDecision>();
    }
}
