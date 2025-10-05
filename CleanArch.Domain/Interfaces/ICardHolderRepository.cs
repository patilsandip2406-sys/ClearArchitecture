using CleanArch.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CleanArch.Domain.Interfaces
{
    public interface ICardHolderRepository
    {
        Task<CardHolderItem[]> GetOutstandingAsync(CardHolderItem[] cardHolderItem, CancellationToken ct = default);
    }
}
