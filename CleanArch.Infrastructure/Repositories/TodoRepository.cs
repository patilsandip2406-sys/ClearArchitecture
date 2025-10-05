using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infrastructure.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly ApplicationDbContext _db;
        public TodoRepository(ApplicationDbContext db) => _db = db;

        public async Task AddAsync(TodoItem item, CancellationToken ct = default)
        {
            await _db.Todos.AddAsync(item, ct);
            await _db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(Guid id, CancellationToken ct = default)
        {
            var existing = await _db.Todos.FindAsync(new object[] { id }, ct);
            if (existing is null) return;
            _db.Todos.Remove(existing);
            await _db.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<TodoItem>> GetAllAsync(CancellationToken ct = default) =>
            await _db.Todos.AsNoTracking().ToListAsync(ct);

        public async Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            await _db.Todos.FindAsync(new object[] { id }, ct);

        public async Task UpdateAsync(TodoItem item, CancellationToken ct = default)
        {
            _db.Todos.Update(item);
            await _db.SaveChangesAsync(ct);
        }
    }
}
