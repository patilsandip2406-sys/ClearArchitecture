using AutoMapper;
using CleanArch.Application.DTOs;
using CleanArch.Domain.Interfaces;
using MediatR;

public class GetAllTodosHandler : IRequestHandler<GetAllTodosQuery, IEnumerable<TodoDto>>
{
    private readonly ITodoRepository _repo;
    private readonly IMapper _mapper;

    public GetAllTodosHandler(ITodoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<TodoDto>> Handle(GetAllTodosQuery request, CancellationToken cancellationToken)
    {
        var todos = await _repo.GetAllAsync(cancellationToken);
        return _mapper.Map<IEnumerable<TodoDto>>(todos);
    }
}
