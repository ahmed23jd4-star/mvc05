using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WebApplication2.context;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly gymdbcontext _dbContext;

        public MemberRepository(gymdbcontext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> AddAsync(member model, CancellationToken ct = default)
        {
            _dbContext.members.Add(model);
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

        public async Task<bool> AnyAsync(Expression<Func<member, bool>> expression, CancellationToken ct = default)
            => await _dbContext.members.AnyAsync(expression, ct);

        public async Task<int> DeleteAsync(member member, CancellationToken ct = default)
        {
            _dbContext.members.Remove(member);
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

        public async Task<member?> FirstOrDefaultAsync(Expression<Func<member, bool>> expression, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<member> query = _dbContext.members;
            if (!tracking)
                query = query.AsNoTracking();

            return await query.FirstOrDefaultAsync(expression, ct);
        }

        public async Task<IEnumerable<member>> GetAllMembersAsync(CancellationToken ct = default)
            => await _dbContext.members.AsNoTracking().ToListAsync(ct);

        public async Task<member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.members.AsNoTracking()
                .Include(m => m.manymembership)
                    .ThenInclude(ms => ms.oneplan)
                .FirstOrDefaultAsync(m => m.id == id, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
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
