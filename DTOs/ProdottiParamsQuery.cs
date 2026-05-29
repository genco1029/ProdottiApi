using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ProdottiApi.DTOs;

public record ProdottiParamsQuery
{
    private const int MaxPageSize = 50;
    private int _pageSize = 10;
    public int Page { get; init; } = 1;
    public int PageSize { get => _pageSize; init => _pageSize = Math.Min(value, MaxPageSize); }
    public string? Categoria { get; init; }
    public string? OrderBy { get; init; }
    public decimal? MinPrice { get; init; }
    public decimal? MaxPrice { get; init; }
}
