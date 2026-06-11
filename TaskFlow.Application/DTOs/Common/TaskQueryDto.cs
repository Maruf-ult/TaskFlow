using System;
using System.Collections.Generic;
using System.Text;

namespace TaskFlow.Application.DTOs.Common
{
    public class TaskQueryDto
    {
        public string? Search { get; set; }
        public string? SortBy { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

    }
}
