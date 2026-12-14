namespace GymManagmentMVC02.ViewModels.Analysis
{
    public class AnalyticalViewModel
    {
        public int TotalMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int ActiveMembers { get; set; }
        public int ActivePlans { get; set; }
        public int UpComingSessions { get; set; }
        public int OnGoingSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotalSessions => UpComingSessions + OnGoingSessions + CompletedSessions;
        public int ActiveMemberShipPercentage
            => TotalMembers == 0 ? 0 : (int) Math.Round((ActiveMembers * 100.0) / TotalMembers);
    }
}
