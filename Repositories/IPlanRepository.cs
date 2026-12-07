using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public interface IPlanRepository
    {
        Task<IEnumerable<plan>> GetAllPlansAsync(CancellationToken cancellationToken = default);

        Task<plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<int> UpdateAsync(CancellationToken ct = default);
    }
}
