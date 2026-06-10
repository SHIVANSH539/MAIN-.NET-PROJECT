using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DBFIRSTDEMO.Models
{
    public class PaginatedList<T> : List<T>
    {
        public int PageIndex { get; private set; }//current page number
        public int TotalPages { get; private set; }//total pages needed
        public int TotalCount { get; private set; }

        public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
        {
            PageIndex = pageIndex;//calculation:divide total students by page size
            TotalCount = count;
            TotalPages = (int)Math.Ceiling(count / (double)pageSize);//

            this.AddRange(items);//add only 10 students to this list
        }

        public bool HasPreviousPage => PageIndex > 1; //for prev page

        public bool HasNextPage => PageIndex < TotalPages; //for next page 

        public static async Task<PaginatedList<T>> CreateAsync(IQueryable<T> source, int pageIndex, int pageSize)
        {
            var count = await source.CountAsync();
            var items = await source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();//grab only the next set of students for the current page
            return new PaginatedList<T>(items, count, pageIndex, pageSize);
        }
    }
}
