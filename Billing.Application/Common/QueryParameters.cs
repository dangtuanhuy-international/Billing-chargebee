using System;
using System.Collections.Generic;
using System.Text;

namespace Billing.Application.Common
{
    public class QueryParameters
    {
        private const int MaxPageSize = 100;

        private int _pageSize = 20;

        // 1-based index
        public int PageIndex { get; set; } = 1;

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : (value <= 0 ? 20 : value);
        }

        public string? SortBy { get; set; }

        public bool SortDescending { get; set; }

        public string? Filter { get; set; }
    }
}
