namespace ConveicitVehicleTracking.DTOs;

public class PaginationQueryDto
{
    private int _pageSize = 10;
    private int _page = 1;

    public int page
    {
        get => _page;
        set => _page = Math.Max(1, value);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Min(Math.Max(1, value), 10);
    }
}