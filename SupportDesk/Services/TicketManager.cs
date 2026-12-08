using SupportDesk.Models;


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

    private readonly Stack<Ticket> _processed = new();
    private readonly TicketStorage _storage;
    private int _nextId = 1;

    public TicketManager(TicketStorage storage)
    {
        _storage = storage;
        LoadFromStorage();
    }

    // Dosyadan okur, kuyrukları ve yığını yeniden kurar.
    private void LoadFromStorage()
    {
        TicketSnapshot? snapshot = _storage.Load();

        if (snapshot is null)
        {
            return;
        }

        _nextId = snapshot.NextId;

        foreach (Ticket ticket in snapshot.Waiting)
        {
            _queues[ticket.Priority].Enqueue(ticket);
        }

        foreach (Ticket ticket in snapshot.Processed)
        {
            _processed.Push(ticket);
        }
    }

    // Mevcut durumu dosyaya yazar.
    private void SaveToStorage()
    {
        // Stack üstten başlayarak dolaşılır, Reverse ile alttan üste çeviriyoruz.
        TicketSnapshot snapshot = new(
            GetWaitingTickets(),
            _processed.Reverse().ToList(),
            _nextId);

        _storage.Save(snapshot);
    }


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
        SaveToStorage();      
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
                SaveToStorage();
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
        SaveToStorage();
        return ticket;
    }

    public List<Ticket> GetWaitingTickets()
    {
        List<Ticket> result = new();

        foreach (TicketPriority priority in ProcessingOrder)
        {
            result.AddRange(_queues[priority]);
        }

        return result;
    }


    // İşlenen taleplerin bekleme sürelerini döndürür.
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
}
    
    

