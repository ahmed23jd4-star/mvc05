using System.Linq.Expressions;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public interface IMemberRepository
    {
        Task<IEnumerable<member>> GetAllMembersAsync(CancellationToken ct = default);

        Task<member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct = default);

        Task<int> AddAsync(member model, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<member, bool>> expression, CancellationToken ct = default);

        Task<member?> FirstOrDefaultAsync(Expression<Func<member, bool>> expression, bool tracking = false, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteAsync(member member, CancellationToken ct = default);
    }
}
