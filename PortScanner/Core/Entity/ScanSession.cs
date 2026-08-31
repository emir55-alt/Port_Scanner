using PortScanner.Core.enums;
using PortScanner.Core.ValueObjects;

namespace PortScanner.Core.Entity;

public class ScanSession
{
    public Guid Id { get; }
    public DateTime StartedAt { get; }
    private readonly List<ScanResult> _results = new();
    public IReadOnlyCollection<ScanResult> Results => _results.AsReadOnly();

    public ScanSession()
    {
        Id = Guid.NewGuid();
        StartedAt = DateTime.Now;
    }

    public void AddResult(ScanResult result)
    {
        _results.Add(result);
    }

    public List<ScanResult> GetOpenPorts()
    {
        return _results.Where(r => r.Status == PortStatus.Open).ToList();
    }
}