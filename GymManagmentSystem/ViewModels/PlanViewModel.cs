namespace GymManagmentSystem.ViewModels
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string PlanName { get; set; }
        public string Description { get; set; }
        public int DurationDay { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

    }
}
