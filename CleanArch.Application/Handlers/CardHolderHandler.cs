using AutoMapper;
using CleanArch.Application.Commands;
using CleanArch.Application.DTOs;
using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Application.Handlers
{
    public class CardHolderHandler : IRequestHandler<CardHolderCommand, CardHolderDto[]>
    {
        private readonly ICardHolderRepository _repo;
        private readonly IMapper _mapper;

        public CardHolderHandler(ICardHolderRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<CardHolderDto[]> Handle(CardHolderCommand request, CancellationToken cancellationToken)
        {
            List<CardHolderItem> cardHolderItem = new List<CardHolderItem>();

            foreach (CardHolderDto holder in request.cardHolders)
            {
                CardHolderItem cardHolderItem1 = new CardHolderItem();
                cardHolderItem1.Name = holder.Name;
                cardHolderItem1.OutstandingAmount = holder.OutstandingAmount;
                cardHolderItem.Add(cardHolderItem1);
            }

            var todo = await _repo.GetOutstandingAsync(cardHolderItem.ToArray());
            return _mapper.Map<CardHolderDto[]>(todo);
        }
    }
}
