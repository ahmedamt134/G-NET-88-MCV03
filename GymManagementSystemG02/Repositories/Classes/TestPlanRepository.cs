using GymManagementSystemG02.Entities;
using GymManagementSystemG02.Repositories.Interfaces;

namespace GymManagementSystemG02.Repositories.Classes
{
    public class TestPlanRepository : IPlanRepository
    {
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

        public Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
    }
}
