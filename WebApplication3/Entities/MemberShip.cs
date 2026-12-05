using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Entities
{
    public class MemberShip: BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; }=null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int PlanId { get; set; }
        public Plan Plan { get; set; }=null!;
        [NotMapped]
        public string status=>StartDate>DateTime.Now?"Upcoming":EndDate<DateTime.Now?"Expired":"Active";
    }
}
