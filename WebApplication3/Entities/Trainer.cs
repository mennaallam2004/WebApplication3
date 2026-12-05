using WebApplication3.Entities.Enums;

namespace WebApplication3.Entities
{
    public class Trainer:GymUser
    {
        public DateTime HireDate { get; set; }
        public Specialties specialties { get; set; }
        public ICollection<Session> Sessions { get; set; }=null!;
    }
}
