namespace PracticeApi.Contracts;

public record ProductDto(int Id, string Name, decimal Price, int Stock);
public record BuyRequest(int Quantity);
public record ProductStats(int TotalCount, int TotalStock, decimal AvgPrice, decimal MaxPrice);