using System.Text.Encodings.Web;
using System.Text.Json;

namespace WeddingInvitation.Services;

public class RsvpRecord
{
    public string FullName { get; set; } = "";
    public bool IsAttending { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.Now;
}

public class RsvpService
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public RsvpService(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "App_Data");
        if (!Directory.Exists(dataDir))
        {
            Directory.CreateDirectory(dataDir);
        }

        _filePath = Path.Combine(dataDir, "rsvps.json");
    }

    public async Task SaveResponseAsync(string fullName, bool isAttending)
    {
        var cleanName = fullName.Trim();
        if (string.IsNullOrWhiteSpace(cleanName)) return;

        await _lock.WaitAsync();
        try
        {
            var list = await ReadAllInternalAsync();

            list.Add(new RsvpRecord
            {
                FullName = cleanName,
                IsAttending = isAttending,
                SubmittedAt = DateTime.Now
            });

            var json = JsonSerializer.Serialize(list, JsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<List<RsvpRecord>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try
        {
            var list = await ReadAllInternalAsync();
            return list.OrderByDescending(x => x.SubmittedAt).ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task DeleteResponseAsync(string fullName, DateTime submittedAt)
    {
        await _lock.WaitAsync();
        try
        {
            var list = await ReadAllInternalAsync();

            var target = list.FirstOrDefault(x => x.FullName == fullName && x.SubmittedAt == submittedAt)
                         ?? list.FirstOrDefault(x => x.FullName == fullName && Math.Abs((x.SubmittedAt - submittedAt).TotalSeconds) < 5)
                         ?? list.FirstOrDefault(x => x.FullName == fullName);

            if (target is not null)
            {
                list.Remove(target);
                var json = JsonSerializer.Serialize(list, JsonOptions);
                await File.WriteAllTextAsync(_filePath, json);
            }
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<RsvpRecord>> ReadAllInternalAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            if (string.IsNullOrWhiteSpace(json)) return [];
            return JsonSerializer.Deserialize<List<RsvpRecord>>(json, JsonOptions) ?? [];
        }
        catch
        {
            return [];
        }
    }
}