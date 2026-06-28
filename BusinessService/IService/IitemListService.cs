using System;
using System.Collections.Generic;
using System.Text;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;
namespace BusinessService.IService
{
    public interface IitemListService
    {
        Task<IEnumerable<ItemListTableDto>> GetAll();
        Task<IEnumerable<ItemListTableDto>> GetByListType(string listtype);
        Task<IEnumerable<ItemListTableDto>> GetCountryList();
        Task<IEnumerable<ItemListTableDto>> GetDepartmentList();
        Task<IEnumerable<ItemListTableDto>> GetDesignationList();
        Task<IEnumerable<ItemListTableDto>> GetSectionList();
        Task<IEnumerable<ItemListTableDto>> GetStateList();
        Task<IEnumerable<ItemListTableDto>> GetLocationList();
        Task<IEnumerable<ItemListTableDto>> GetCompanyList();
        Task<IEnumerable<ItemListTableDto>> GetGenericListByType(string listtype);
    }
}
