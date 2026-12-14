using GymManagmentMVC02.Models;
using System.Linq.Expressions;

namespace GymManagmentMVC02.Repositories.Interfaces
{
    public interface IMemberRepo : IGenericRepo<Member>
    {
        Task<string?> GetPhotoAsync(int memberid, CancellationToken ct=default);

    }
}
