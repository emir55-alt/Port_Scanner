namespace PortScanner.Core.ValueObjects;

public record ScanTarget
{
 public string Host { get; }
 public int Port { get;  }

 public ScanTarget(string host, int port)
 {
   if (string.IsNullOrWhiteSpace(host))
    {
     throw new ArgumentException("Host darf nicht Null/leer sein");
    }
   if (port is < 1 or > 65535)
    {
     throw new ArgumentOutOfRangeException(nameof(port), "Port Muss zwischen 1 und 65535 liegen");
    }
   Host = host;
   Port = port;
  }
}