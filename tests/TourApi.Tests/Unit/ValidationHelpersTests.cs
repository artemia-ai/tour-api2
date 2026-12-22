using TourApi.Api.Services;
using Xunit;

namespace TourApi.Tests.Unit;

public class ValidationHelpersTests
{
    [Theory]
    [InlineData("+79001234567", "Петров П.П.", true)]     // T-01
    [InlineData("+79001234567", "", false)]                 // T-02
    [InlineData("", "Петров П.П.", false)]
    [InlineData("   ", "   ", false)]
    public void IsValidClient_ReturnsExpected(string phone, string fullName, bool expected)
    {
        // Act
        var result = ValidationHelpers.IsValidClient(phone, fullName);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("2026-12-19", "2026-12-20", true)]   // T-04
    [InlineData("2026-12-20", "2026-12-19", false)]  // T-03
    [InlineData("2026-12-20", "2026-12-20", false)]
    public void IsValidTourDates_ReturnsExpected(string start, string end, bool expected)
    {
        var s = DateOnly.Parse(start);
        var e = DateOnly.Parse(end);
        Assert.Equal(expected, ValidationHelpers.IsValidTourDates(s, e));
    }

    [Theory]
    [InlineData("новая", true)]       // T-06
    [InlineData("забронирована", true)]
    [InlineData("отменена", false)]   // T-05
    [InlineData("", false)]
    public void IsValidStatus_ReturnsExpected(string status, bool expected)
    {
        Assert.Equal(expected, ValidationHelpers.IsValidStatus(status));
    }

    [Fact]
    public void AveragePrice_EmptyList_ReturnsZero()   // T-07
    {
        Assert.Equal(0, ValidationHelpers.AveragePrice([]));
    }

    [Fact]
    public void MaxPrice_ReturnsMax()                  // T-08
    {
        Assert.Equal(500, ValidationHelpers.MaxPrice([100m, 500m, 250m]));
    }

    [Fact]
    public void MaxPrice_EmptyList_ReturnsZero()
    {
        Assert.Equal(0, ValidationHelpers.MaxPrice([]));
    }
}