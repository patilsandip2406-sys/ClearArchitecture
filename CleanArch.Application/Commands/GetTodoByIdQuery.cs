using CleanArch.Application.DTOs;
using MediatR;

public record GetTodoByIdQuery(Guid Id) : IRequest<TodoDto?>;