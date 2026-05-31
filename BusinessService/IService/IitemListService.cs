using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
namespace BusinessService.IService
{
    public interface IitemListService
    {
        Task<IEnumerable<ItemListTableDto>> GetAll();
        Task<IEnumerable<ItemListTableDto>> GetByListType(string listtype);

    }
}
