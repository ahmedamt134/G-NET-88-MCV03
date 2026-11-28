using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public Task<string?> GetAllAsync(CancellationToken ct)
        {
            throw new NotImplementedException();
        }

        public Task<string?> GetAllAsync()
        {
            throw new NotImplementedException();
        }

        public Task<Plan?> GetplanByIdAsync(int id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }



        public async Task<Plan?> GetPlansAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Plans.FindAsync([id], cancellationToken: ct);
        }

        public Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task<int?> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex) 
            {
                Console.WriteLine(ex);

                return 0;
            }
        }
    }
}
