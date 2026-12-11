namespace GymManagmentMVC02.ViewModels.Plan
{
    public class GetEditPlanVm
    {
        public int Id { get; set; }
        public String Name { get; set; }
        public String Description { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public bool IsActive { get; set; }
    }
}
