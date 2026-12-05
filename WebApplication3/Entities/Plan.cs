namespace WebApplication3.Entities
{
    public class Plan: BaseEntity
    {
        public string Name { get; set; }=null!;
        public string Description { get; set; }=default!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
        public ICollection<MemberShip>PlanSubscriptions {get;set; }=null!;
    }
}
