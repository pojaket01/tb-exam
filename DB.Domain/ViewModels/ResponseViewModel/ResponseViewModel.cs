using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Domain.ViewModels.ResponseViewModel
{
    public class ResponseDataViewModel
    {
        public int Status { get; set; }
        public object? ResultData { get; set; }
    }
    public class ResponseMessageViewModel
    {
        public int Status { get; set; }
        public string Message { get; set; } = "";
    }
}
