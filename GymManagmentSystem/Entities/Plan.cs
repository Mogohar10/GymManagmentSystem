namespace GymManagmentSystem.Entities
{
    public class Plan : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int DurationDay { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MemberShip> Members { get; set; }
    }
}
