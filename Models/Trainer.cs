using GymManagmentMVC02.Models.Enums;

namespace GymManagmentMVC02.Models
{
    public class Trainer:Human
    {

        public Specialties Special { get; set; }


        public List<Session> sessions = new List<Session>();
    }
}
