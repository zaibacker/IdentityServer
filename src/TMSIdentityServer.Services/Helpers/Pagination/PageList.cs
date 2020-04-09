using System;
using System.Collections.Generic;
using System.Linq;

namespace TMSIdentityServer.Services.Helpers.Pagination
{
    public class PagedList<T>
    {
        public int CurrentPage { get; private set; }

        public int TotalPages { get; private set; }

        public int PageSize { get; private set; }

        public int TotalCount { get; private set; }

        public string FirstPage { get; private set; }

        public string LastPage { get; private set; }

        public string PreviousPage { get; private set; }

        public string NextPage { get; private set; }

        public IEnumerable<T> Users{ get; private set; }

        public bool HasPrevious
            => (CurrentPage > 1);

        public bool HasNext
            => (CurrentPage < TotalPages);

        private PagedList(IEnumerable<T> items, int count, int pageNumber, int pageSize, string url)
        {
            TotalCount = count;
            PageSize = pageSize;
            CurrentPage = pageNumber;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            Users = items;
            FirstPage = url + "1";
            LastPage = url + TotalPages;

            if (HasPrevious)
                PreviousPage = url +  (CurrentPage - 1);

            if (HasNext)
                NextPage = url +  (CurrentPage + 1);
        }
        
        public static PagedList<T> Create(IList<T> source, int pageNumber, int pageSize, string url)
        {
            var count = source.Count;
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            return new PagedList<T>(items, count, pageNumber, pageSize, url);
        }

        public static PagedList<T> CreateDefault()
        {
            return new PagedList<T>();
        }

        private PagedList()
        { }
    }
}
