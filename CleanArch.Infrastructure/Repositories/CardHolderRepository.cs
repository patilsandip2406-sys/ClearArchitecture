using CleanArch.Domain.Entities;
using CleanArch.Domain.Interfaces;
using CleanArch.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CleanArch.Infrastructure.Repositories
{
    public class CardHolderRepository : ICardHolderRepository
    {

        public async Task<CardHolderItem[]> GetOutstandingAsync(CardHolderItem[] cardHolders, CancellationToken ct = default)
        {
            if (cardHolders == null)
                return null;

            List<CardHolderItem> outstandingCardHolders = new List<CardHolderItem>();
            foreach (CardHolderItem holder in cardHolders)
            {
                if (holder.OutstandingAmount > 0)
                {
                    outstandingCardHolders.Add(holder);
                }
            }
            return outstandingCardHolders.ToArray();
        }


    }
}
