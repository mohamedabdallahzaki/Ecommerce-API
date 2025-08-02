using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public class QueryParameters
    {
        private const int DefaultPageSize = 5;
        private const int MaxPageCount = 10;
        public int? BrandId {  get; set; }

        public int? TypeId { get; set; }

        public SortingType sorting { set; get; }

        public int PageIndex { get; set; } = 1;


        private int pageSize = DefaultPageSize;

        public int PageSize 
        {
            get { return pageSize; }
            set {  pageSize = value > MaxPageCount ? MaxPageCount : value ; }

        }



        
    }
}
