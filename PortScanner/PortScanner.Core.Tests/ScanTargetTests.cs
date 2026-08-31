using PortScanner.Core.ValueObjects;
using Xunit;

namespace PortScanner.Core.Tests;

public class ScanTargetTests
{
    [Fact]
    public void ScanTargetSuccess()
    {
        ScanTarget st = new ScanTarget("127.0.0.1", 80);
        Assert.NotNull(st);
    }
    
    [Fact]
    public void ScanTargetException()
    {
        Assert.Throws<ArgumentException>(() =>  new ScanTarget("", 12));
        Assert.Throws<ArgumentOutOfRangeException>(() =>  new ScanTarget("127.0.0.1", 700000));
        
    }
}