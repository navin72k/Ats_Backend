using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessService.IService
{
    public interface ILoggerService
    {
        Task Add(string message);
        Task Add(string statuscode, string message);
    }
}
