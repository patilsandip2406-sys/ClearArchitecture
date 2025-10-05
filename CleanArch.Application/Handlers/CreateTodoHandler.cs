using AutoMapper;
using CleanArch.Application.DTOs;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using MediatR;

public class CreateTodoHandler : IRequestHandler<CreateTodoCommand, TodoDto>
{
    private readonly ITodoRepository _repo;
    private readonly IMapper _mapper;

    public CreateTodoHandler(ITodoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<TodoDto> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var todo = new TodoItem(request.Title, request.Description);
        await _repo.AddAsync(todo, cancellationToken);
        return _mapper.Map<TodoDto>(todo);
    }

}