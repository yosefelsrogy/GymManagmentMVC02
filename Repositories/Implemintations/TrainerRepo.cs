using GymManagmentMVC02.Models;
using GymManagmentMVC02.Models.Configurations;
using GymManagmentMVC02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Implemintations
{
    public class TrainerRepo : GenericRepo<Trainer>, ITrainerRepo
    {
        public TrainerRepo(GymDbContext dbcontext) : base(dbcontext)
        {
        }
    }
}