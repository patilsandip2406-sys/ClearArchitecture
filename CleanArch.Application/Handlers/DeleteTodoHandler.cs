using MediatR;
using CleanArch.Domain.Interfaces;

public class DeleteTodoHandler : IRequestHandler<DeleteTodoCommand, Unit>
{
    private readonly ITodoRepository _repo;

    public DeleteTodoHandler(ITodoRepository repo) => _repo = repo;

    public async Task<Unit> Handle(DeleteTodoCommand request, CancellationToken cancellationToken)
    {
        await _repo.DeleteAsync(request.Id, cancellationToken);
        return Unit.Value;
    }
}
