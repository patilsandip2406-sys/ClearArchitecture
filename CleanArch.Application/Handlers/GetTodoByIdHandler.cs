using AutoMapper;
using CleanArch.Application.DTOs;
using CleanArch.Domain.Interfaces;
using MediatR;

public class GetTodoByIdHandler : IRequestHandler<GetTodoByIdQuery, TodoDto?>
{
    private readonly ITodoRepository _repo;
    private readonly IMapper _mapper;

    public GetTodoByIdHandler(ITodoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<TodoDto?> Handle(GetTodoByIdQuery request, CancellationToken cancellationToken)
    {
        var todo = await _repo.GetByIdAsync(request.Id, cancellationToken);
        return todo is null ? null : _mapper.Map<TodoDto>(todo);
    }
}
