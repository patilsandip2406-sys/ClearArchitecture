using CleanArch.Domain.Entities;

namespace CleanArch.Domain.Interfaces
{
    public interface ITodoRepository
    {
        Task<TodoItem?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<IEnumerable<TodoItem>> GetAllAsync(CancellationToken ct = default);
        Task AddAsync(TodoItem item, CancellationToken ct = default);
        Task UpdateAsync(TodoItem item, CancellationToken ct = default);
        Task DeleteAsync(Guid id, CancellationToken ct = default);
    }
}
