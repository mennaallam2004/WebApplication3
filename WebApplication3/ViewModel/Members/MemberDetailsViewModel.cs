namespace WebApplication3.ViewModel.Members
{
    public class MemberDetailsViewModel: MemberViewModel
    {

        public string? PlanName { get; set; }=null!;
        public string DateOfBirth { get; set; }=null!;
        public string? MembershipStartDate { get; set; }=null!;
        public string? MembershipEndDate { get; set; }=null!;
        public string? MembershipStatus { get; set; }=null!;
        public string Address { get; set; }=null!;
    }
}
