namespace GymManagmentMVC02.Models
{
    public class Member:Human
    {
        public string? Photo { get; set; }
        public List<PlanMember> Plans { get; set; }  
    }
}
