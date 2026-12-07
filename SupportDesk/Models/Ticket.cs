namespace SupportDesk.Models;

public class Ticket
{
    public int Id { get; init;}
    public required string CustomerName { get; init; }
    public required string Subject { get; init; }
    public TicketPriority Priority { get; init; }
    public TicketStatus Status { get; set; } = TicketStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? ResolvedAt { get; set; }
}

   
    
    

