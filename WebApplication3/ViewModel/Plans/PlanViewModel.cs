namespace WebApplication3.ViewModel.Plan
{
    public class PlanViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }=null!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public string Description { get; set; }=default!;
        public bool IsActive { get; set; }
    }
}
