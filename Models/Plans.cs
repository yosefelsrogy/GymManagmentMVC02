namespace GymManagmentMVC02.Models
{
    public class Plans:BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }

   
        public List<PlanMember> Members { get; set; }    
    }
}
