using System.Text.Json;
using System.Text.Json.Serialization;
using SupportDesk.Models;

namespace SupportDesk.Services;

// Dosyaya yazılacak verinin tamamı.
public record TicketSnapshot(List<Ticket> Waiting, List<Ticket> Processed, int NextId);

public class TicketStorage
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly string _filePath;

    public TicketStorage(string filePath)
    {
        _filePath = filePath;
    }

    public void Save(TicketSnapshot snapshot)
    {
        try
        {
            string json = JsonSerializer.Serialize(snapshot, Options);
            File.WriteAllText(_filePath, json);
        }
        catch (IOException ex)
        {
            Console.WriteLine($"⚠️ Yazma izni yok:  {ex.Message}");
        }
    }

    // Dosya yoksa ya da bozuksa null döner.
    public TicketSnapshot? Load()
    {
        if (!File.Exists(_filePath))
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<TicketSnapshot>(json, Options);
        }
        catch (JsonException)
        {
            Console.WriteLine("⚠️ Veri dosyası okunamadı, boş başlanıyor.");
            return null;
        }
        catch (IOException ex)
        {
            Console.WriteLine($"⚠️ Dosya okunamadı:  {ex.Message}");
            return null;
        }
    }
}




