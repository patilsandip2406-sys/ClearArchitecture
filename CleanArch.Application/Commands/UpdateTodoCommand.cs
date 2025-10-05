using MediatR;

public record UpdateTodoCommand(Guid Id, string Title, string? Description) : IRequest<Unit>;