using CleanArch.Application.DTOs;
using MediatR;

public record GetAllTodosQuery() : IRequest<IEnumerable<TodoDto>>;