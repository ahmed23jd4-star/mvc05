using System.Linq.Expressions;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<membership, bool>> predicate, CancellationToken cancellationToken = default);
    }
}
