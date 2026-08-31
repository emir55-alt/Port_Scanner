using PortScanner.Core.enums;

namespace PortScanner.Core.ValueObjects;

public record ScanResult(ScanTarget Target, PortStatus Status);