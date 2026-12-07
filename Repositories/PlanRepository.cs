using Microsoft.EntityFrameworkCore;
using WebApplication2.context;
using WebApplication2.entites;

namespace WebApplication2.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private readonly gymdbcontext _dbcontext;

        public PlanRepository(gymdbcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        public async Task<IEnumerable<plan>> GetAllPlansAsync(CancellationToken cancellationToken = default)
        {
            return await _dbcontext.plans
                                   .AsNoTracking()
                                   .ToListAsync(cancellationToken);
        }

        public async Task<plan?> GetPlanByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _dbcontext.plans.FindAsync(new object[] { id }, cancellationToken);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
