using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.Models.Entities
{
    public abstract class GymUser : BaseEntity
    {
        public string Name { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public Address Address { get; set; }

    }
}
