using System;

public class PaginationResponseModel<T>
{
    public int CurrentPage { get { return _PageModel.PageNumber; } }
    public int PageSize { get { return _PageModel.PageSize; } }
    public int TotalPageCount
    {
        get
        {
            var pageSize = (double)Data.Count() / _PageModel.PageSize;
            return (int)Math.Ceiling(pageSize);
        }
    }
    public int TotalCount
    {
        get { return Data.Count(); }
    }
    public IEnumerable<T> Data { get; set; } = default!;

    private PaginationRequestModel _PageModel = new();

    public PaginationRequestModel SetPageModel
    {
        set { _PageModel = value; }
    }
}
