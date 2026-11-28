using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private  readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;


        }
        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Memberships.AnyAsync(predicate, ct);
        }
    }
}
