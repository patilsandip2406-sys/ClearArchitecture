using CleanArch.Application.DTOs;
using MediatR;

namespace CleanArch.Application.Commands
{
    public record CardHolderCommand(CardHolderDto[] cardHolders) : IRequest<CardHolderDto[]>;
   
}
