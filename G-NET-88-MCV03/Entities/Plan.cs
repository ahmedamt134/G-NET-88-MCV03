using System.ComponentModel.DataAnnotations;

namespace GymManagementSystemG02.Entities
{
    public class Plan : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        [Range(1,365,ErrorMessage = "Out of Duration Range")]
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<Membership> Members { get; set; }

    }
}
