using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessModelLayer.Response
{
    public class ResponseMessage
    {
        public string Message { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
    }
}
