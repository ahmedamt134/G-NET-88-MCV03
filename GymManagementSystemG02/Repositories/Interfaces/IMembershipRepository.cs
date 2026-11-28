using GymManagementSystemG02.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
