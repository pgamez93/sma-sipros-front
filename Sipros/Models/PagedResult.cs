using System.Collections.Generic;

namespace Sipros.Models
{
    public class PagedResult<T> where T : class
    {
        public int CurrentPage { get; set; } = 1;
        public int PageCount { get; set; }
        public int PageSize { get; set; } = 10;
        public int RowCount { get; set; }
        public IList<T> Results { get; set; }
        public int FirstRowOnPage { get; set; }
        public int LastRowOnPage { get; set; }
    }
}