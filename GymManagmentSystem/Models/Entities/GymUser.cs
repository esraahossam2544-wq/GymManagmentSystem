namespace GymManagmentSystem.Models.Entities
{
    public abstract class GymUser:BaseEntity
    {
        public string Name { get; set; }
        public int Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

    }
}
