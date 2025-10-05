namespace CleanArch.Domain.Entities
{
    public class CardHolderItem
    {
        public string Name { get; set; }
        public decimal OutstandingAmount { get; set; }
        //public CardHolderItem(string Name, decimal OutstandingAmount)
        //{
        //    if (string.IsNullOrWhiteSpace(Name)) throw new ArgumentException("Name required", nameof(Name));
        //    Name = Name;
        //    OutstandingAmount = OutstandingAmount;
        //}
    }
}
