namespace GymManagmentMVC02.Models
{
    public class Session:BaseEntity
    {
        public int Capacity { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }


        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = default!; 
    }
}
