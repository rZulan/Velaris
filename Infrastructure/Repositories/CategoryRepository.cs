using Application.Common.Interfaces;
using Application.Common.MiscModels;
using Domain.Entities.Setup;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public IQueryable<Category> AsQueryable()
        {
            return _context.Categories.AsQueryable();
        }

        public async Task<IEnumerable<Category>> GetAllAsync(PaginationParams paginationParams, ActiveParams activeParams, SearchParams searchParams)
        {

            IQueryable<Category> query = _context.Categories
                .Include(c => c.RecordLists!)
                    .ThenInclude(rl => rl.Records)
                        .ThenInclude(r => r.Deductions)
                .AsQueryable();

            if (activeParams.IsActive is not null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.Code.ToLower().Contains(searchTerm)
                );
            }

            if (paginationParams.UsePagination)
            {
                query = query
                    .Skip((paginationParams.PageNumber - 1) * paginationParams.PageSize)
                    .Take(paginationParams.PageSize);
            }

            return await query.ToListAsync();
        }

        public async Task<int> GetTotalCountAsync(ActiveParams activeParams, SearchParams searchParams)
        {
            IQueryable<Category> query = _context.Categories
                    .AsQueryable();

            if (activeParams.IsActive != null)
            {
                query = query.Where(r => r.IsActive == activeParams.IsActive);
            }

            if (!string.IsNullOrWhiteSpace(searchParams.SearchTerm))
            {
                string searchTerm = searchParams.SearchTerm.Trim().ToLower();
                query = query.Where(r =>
                    r.Name.ToLower().Contains(searchTerm) ||
                    r.Code.ToLower().Contains(searchTerm)
                );
            }

            return await query.CountAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            IQueryable<Category> query = _context.Categories
                    .Include(c => c.RecordLists!)
                        .ThenInclude(rl => rl.Records)
                            .ThenInclude(r => r.Deductions)
                    .AsQueryable();


            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(Category entity)
        {
            await _context.Categories.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Category entity)
        {
            _context.Categories.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<SetupDuplicateParams> CheckDuplicateAsync(int id, string code, string name)
        {
            var existingParams = new SetupDuplicateParams
            {
                CodeDuplicate = await _context.Categories.AnyAsync(c => c.Code.ToLower() == code.ToLower() && c.Id != id),
                NameDuplicate = await _context.Categories.AnyAsync(c => c.Name.ToLower() == name.ToLower() && c.Id != id)
            };

            return existingParams;
        }
    }
}
