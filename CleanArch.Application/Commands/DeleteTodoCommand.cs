using MediatR;

public record DeleteTodoCommand(Guid Id) : IRequest<Unit>;