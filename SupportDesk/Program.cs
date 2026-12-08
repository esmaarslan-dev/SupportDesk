using System.Text;
using SupportDesk.Models;
using SupportDesk.Services;

namespace SupportDesk;

class Program
{
    static readonly TicketManager manager = new(new TicketStorage(Path.Combine(AppContext.BaseDirectory, "tickets.json")));

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        bool running = true;

        while (running)
        {
            ShowMenu();
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddTicket();
                    break;
                case "2":
                    ListWaiting();
                    break;
                case "3":
                    ProcessNext();
                    break;
                case "4":
                    UndoLast();
                    break;
                case "5":
                    ShowStatistics();
                    break;
                case "0":
                    running = false;
                    Console.WriteLine("Görüşmek üzere!");
                    break;
                default:
                    Console.WriteLine("Geçersiz seçim, tekrar deneyin.");
                    break;
            }
        }

        static void UndoLast()
        {
            Ticket? ticket = manager.UndoLast();

            if (ticket is null)
            {
                Console.WriteLine("Geri alınacak işlem yok.");
                return;
            }
            Console.WriteLine($"↩️ Talep #{ticket.Id} geri alındı ve kuyruğa eklendi: {ticket.CustomerName} - {ticket.Subject} ");
        }

        static void ShowStatistics()
        {
            var stats = manager.GetStatistics();

            Console.WriteLine();
            Console.WriteLine("=== İstatistikler ===");
            Console.WriteLine($"Bekleyen talep     :  {stats.Waiting}");
            Console.WriteLine($"İşlenen talep      :  {stats.Processed}");
            Console.WriteLine($"Ortalama bekleme   :  {stats.Average:hh\\:mm\\:ss}");
            Console.WriteLine($"En uzun bekleme    :  {stats.Longest:hh\\:mm\\:ss}");
        }

    }

    static void ShowMenu()
    {
        Console.WriteLine();
        Console.WriteLine("=== SupportDesk ===");
        Console.WriteLine("1 - Talep Ekle");
        Console.WriteLine("2 - Bekleyen talepleri listele");
        Console.WriteLine("3 - Sıradaki telebi işle");
        Console.WriteLine("4 - Son işlemi geri al");
        Console.WriteLine("5 - İstatislikler");
        Console.WriteLine("0 - Çıkış");
        Console.WriteLine("Seçiminiz: ");
    }

    static void AddTicket()
    {
        Console.Write("Müşteri adı: ");
        string customer = Console.ReadLine() ?? "";
        Console.Write("Konu: ");
        string subject = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(customer) || string.IsNullOrWhiteSpace(subject))
        {
            Console.WriteLine("Müşteri adı ve konu boş olamaz.");
            return;
        }

        Console.Write("Öncelik (1: Düşük, 2: Normal, 3: Acil): ");
        string input = Console.ReadLine() ?? "";

        TicketPriority? priority = input switch
        {
            "1" => TicketPriority.Low,
            "2" => TicketPriority.Normal,
            "3" => TicketPriority.Urgent,
            _ => null
        };

        if (priority is null)
        {
            Console.WriteLine("Geçersiz öncelik.");
            return;
        }

        Ticket ticket = manager.Add(customer.Trim(), subject.Trim(), priority.Value);
        Console.WriteLine($"✅ Talep #{ticket.Id} eklendi ({PriorityText(ticket.Priority)}).");
    }

    static void ListWaiting()
    {
        List<Ticket> waiting = manager.GetWaitingTickets();

        if (waiting.Count == 0)
        {
            Console.WriteLine("Bekleyen talep yok.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Sıra | Id | Öncelik | Müşteri      | Konu");
        Console.WriteLine("--------------------------------------------------------");

        int order = 1;
        foreach (Ticket t in waiting)
        {
            Console.WriteLine($"{order,4} | {t.Id,2} | {PriorityText(t.Priority),-7} | {t.CustomerName,-12} | {t.Subject}");
            order++;
        }
    }

    static void ProcessNext()
    {
        Ticket? ticket = manager.ProcessNext();

        if (ticket is null)
        {
            Console.WriteLine("İşlenecek talep yok.");
            return;
        }

        Console.WriteLine($"🛠️ Talep #{ticket.Id} işlendi: {ticket.CustomerName} - {ticket.Subject} ({PriorityText(ticket.Priority)})");
    }

    static string PriorityText(TicketPriority priority) => priority switch
    {
        TicketPriority.Urgent => "Acil",
        TicketPriority.Normal => "Normal",
        TicketPriority.Low => "Düşük",
        _ => "?"
    };



}
