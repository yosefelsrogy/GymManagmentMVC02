using GymManagement.ViewModels.Trainers;

namespace GymManagmentMVC02.ViewModels
{
    public class TrainerDetailsViewModel:TrainerViewModel
    {

        public string DateOfBirth { get; set; }
        public string Address { get; set; }
        public string? MemberShipStatus { get; set; }
        public string? MemberShipStartDate { get; set; }
        public string? MemberShipEndDate { get; set; }
        public object PlanName { get; internal set; }

    }
}
