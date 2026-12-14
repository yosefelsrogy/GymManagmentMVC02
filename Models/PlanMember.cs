namespace GymManagmentMVC02.Models
{
    public class PlanMember:BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; }
        public int PlanId { get; set; }
        public Plans Plan { get; set; }

        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status => StartDate > DateTime.Now?"Upcoming"
                                                 :EndDate > DateTime.Now ? "Active"
                                                        :"Expired";

    }
}
