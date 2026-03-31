using System;

public class PaginationRequestModel
{
    public int PageNumber { get; set; } = 1;
    private int _PageSize = 50;
    private List<String> _OrderList = new List<string>();
    
    //public string OrderDir { get; set; } = "ASC";

    // Sort Direction
    private SortDirection _SortDirection = SortDirection.ASC;
    public SortDirection SortDirection { get { return _SortDirection; } }
    public string SortDir
    {
        set
        {
            if (Enum.TryParse(typeof(SortDirection), value, true, out object? result) && result is SortDirection dir)
                _SortDirection = dir;
            else
                _SortDirection = SortDirection.ASC;
        }
    }

    public int PageSize
    {
        get { return _PageSize; }
        set { _PageSize = value > _PageSize ? _PageSize : value; }
    }

    public List<String> OrderList
    {
        get { return _OrderList; }
    }

    public string? OrderBy
    {
        set { _OrderList = value?.Split(',').ToList() ?? []; }
        get;
    }
    public string? SearchString { get; set; }

    public List<String> SearchColumns { get; set; } = [];
}
