namespace FleetManagement.Application.DTOs;

/// <summary>Query parameters driving the vehicle list: search, sort, and pagination.</summary>
public class VehicleQueryParams
{
    /// <summary>Keyword filter applied across Make, Model, Color, and VIN.</summary>
    public string? Search { get; set; }

    /// <summary>Column to sort by (e.g. make, model, year, price). Defaults to creation order.</summary>
    public string? SortBy { get; set; }

    /// <summary>Sort direction: "asc" or "desc".</summary>
    public string? SortDir { get; set; }

    private int _page = 1;
    public int Page
    {
        get => _page;
        set => _page = value < 1 ? 1 : value;
    }

    private int _pageSize = 6;
    public int PageSize
    {
        get => _pageSize;
        // Clamp to the spec's supported sizes plus a sane upper bound.
        set => _pageSize = value <= 0 ? 6 : (value > 100 ? 100 : value);
    }
}
