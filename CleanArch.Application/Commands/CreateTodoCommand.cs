using CleanArch.Application.DTOs;
using MediatR;
using System;

public record CreateTodoCommand(string Title, string? Description) : IRequest<TodoDto>;
