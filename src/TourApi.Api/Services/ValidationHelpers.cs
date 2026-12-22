namespace TourApi.Api.Services;

public static class ValidationHelpers
{
    public static bool IsValidClient(string phone, string fullName)
        => !string.IsNullOrWhiteSpace(phone) && !string.IsNullOrWhiteSpace(fullName);

    public static bool IsValidTourDates(DateOnly start, DateOnly end)
        => end > start;

    public static bool IsValidStatus(string status)
        => status is "новая" or "в работе" or "забронирована" or "отказ";

    public static decimal AveragePrice(IEnumerable<decimal> prices)
    {
        var list = prices.ToList();
        return list.Count == 0 ? 0 : list.Average();
    }

    public static decimal MaxPrice(IEnumerable<decimal> prices)
    {
        var list = prices.ToList();
        return list.Count == 0 ? 0 : list.Max();
    }
}