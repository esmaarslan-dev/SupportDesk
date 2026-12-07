using SupportDesk.Models;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace SupportDesk.Services;

public class TicketManager
{
    // Öncelik sırası : önce Acil, sonra Normal, sonra Düşük
    private static readonly TicketPriority[] ProcessingOrder =
        [TicketPriority.Urgent, TicketPriority.Normal, TicketPriority.Low];
    
    private readonly Dictionary<TicketPriority, Queue<Ticket>> _queues = new()
    
    {
        [TicketPriority.Urgent] = new(),
        [TicketPriority.Normal] = new(),
        [TicketPriority.Low] = new()
    };

    private int _nextId = 1;

    // İşlenen talepler (geri alma için). Son işlenen en üstte durur.
    private readonly Stack<Ticket> _processed = new();

    // yeni talep ekler, eklenen talebi döndürür.
    public Ticket Add(string customerName, string subject, TicketPriority priority)
    {
        Ticket ticket = new()
        {
            Id = _nextId,
            CustomerName = customerName,
            Subject = subject,
            Priority = priority,
        };

        _queues[priority].Enqueue(ticket);
        _nextId++;
        return ticket;
    }

    // Sıradaki talebi kuyruktan çıkarır. Bekleyen yoksa null döner.
    public Ticket? ProcessNext()
    {
        foreach (TicketPriority priority in ProcessingOrder)
        {
            if (_queues[priority].Count > 0)
            {
                Ticket ticket = _queues[priority].Dequeue();
                ticket.Status = TicketStatus.Resolved;
                ticket.ResolvedAt = DateTime.Now;
                _processed.Push(ticket);
                return ticket;
            }
        }

        return null;
    }


        // Son işlenen talebi geri kuyruğa koyar. Geri alınacak talep yoksa null döner.
        public Ticket? UndoLast()
    {
        if (_processed.Count == 0)
        {
            return null;
        }

        Ticket ticket = _processed.Pop();
        ticket.Status = TicketStatus.Open;
        ticket.ResolvedAt = null;
        _queues[ticket.Priority].Enqueue(ticket);
        return ticket;
    }

    // İşlenmiş taleplerin bekleme sürelerini döndürür.
    private List<TimeSpan> GetWaitTimes()
    {
        List<TimeSpan> times = new();

        foreach (Ticket ticket in _processed)
        {
            if (ticket.ResolvedAt is not null)
            {
                times.Add(ticket.ResolvedAt.Value - ticket.CreatedAt);
            }
        }

        return times;
    }

    // İstatislikleri tek pakette döndürür.
    public (int Waiting, int Processed, TimeSpan Average, TimeSpan Longest) GetStatistics()
    {
        List<TimeSpan> times = GetWaitTimes();

        int waiting = GetWaitingTickets().Count;
        int processed = _processed.Count;

        if (times.Count == 0)
        {
            return (waiting, processed, TimeSpan.Zero, TimeSpan.Zero);
        }

        TimeSpan average = TimeSpan.FromTicks((long)times.Average(t => t.Ticks));
        TimeSpan longest = times.Max();

        return (waiting, processed, average, longest);
    }
    


    // Bekleyen tüm talepleri işlenme sırasıyla döndürür.
    public List<Ticket> GetWaitingTickets()
    {
        List<Ticket> result = new();

        foreach (TicketPriority priority in ProcessingOrder)
        {
            result.AddRange(_queues[priority]);
        }

        return result;
    }

    
        
    
}
    
    

