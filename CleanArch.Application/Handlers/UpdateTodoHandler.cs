using MediatR;
using CleanArch.Domain.Interfaces;

public class UpdateTodoHandler : IRequestHandler<UpdateTodoCommand, Unit>
{
    private readonly ITodoRepository _repo;

    public UpdateTodoHandler(ITodoRepository repo) => _repo = repo;

    public async Task<Unit> Handle(UpdateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = await _repo.GetByIdAsync(request.Id, cancellationToken);
        if (todo is null) throw new KeyNotFoundException($"Todo with Id {request.Id} not found");

        todo.Update(request.Title, request.Description);
        await _repo.UpdateAsync(todo, cancellationToken);

        return Unit.Value;
    }
}
