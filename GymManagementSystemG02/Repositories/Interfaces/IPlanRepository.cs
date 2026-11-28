using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories.Interfaces
{
    public interface IPlanRepository
    {
        Task<string?> GetAllAsync(CancellationToken ct);
        Task<string?> GetAllAsync();
        Task<IEnumerable<Plan>> GetPlansAsync(CancellationToken ct = default);
        Task<Plan?> GetplanByIdAsync(int id, CancellationToken ct = default);
        Task<Plan?> UpdateAsync(CancellationToken ct);


    }
}
