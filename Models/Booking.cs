namespace DOTNETPROJECT.Models;

public class Booking : BaseEntity
{
    public string CustomerName { get; set; }
    public int TicketCount { get; set; }
    public decimal Amount { get; set; }
    public Show Show { get; set; }

    public Booking(int id, string customerName, int ticketCount, decimal amount, Show show)
    {
        Id = id;
        this.CustomerName = customerName;
        this.TicketCount = ticketCount;
        this.Amount = amount;
        this.Show = show;
    }
}