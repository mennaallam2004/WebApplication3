namespace WebApplication3.Entities
{
    public class Session: BaseEntity
    {
        public DateTime StartDate{ get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }=null!;
        public string Description { get; set; }=null!;
        public int capacity { get; set; }
    }
}
