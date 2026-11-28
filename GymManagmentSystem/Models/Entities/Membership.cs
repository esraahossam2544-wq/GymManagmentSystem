using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Cryptography.Xml;

namespace GymManagmentSystem.Models.Entities
{
    public class Membership : BaseEntity
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan plan { get; set; } = default!;

        [NotMapped]
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now) return "Expired";
                else return "Active";


            }

        }


    }
}