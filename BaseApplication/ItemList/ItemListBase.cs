using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
namespace BaseApplication.ItemList
{
    public class ItemListBase
    {
        private readonly IitemListService _itemListService;
        private readonly IMapper _mapper;
        public ItemListBase(IitemListService itemListService,IMapper mapper)
        {
            _itemListService = itemListService;
            _mapper = mapper;
        }
        public async Task<IEnumerable<ItemListResponse>> GetAll()
        {
            var data=await _itemListService.GetAll();
            var mappedData= _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }
        public async Task<IEnumerable<ItemListResponse>> GetListByListId(string listtype)
        {
            var data=await _itemListService.GetByListType(listtype);
            var mappedData=_mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }
        public async Task<IEnumerable<ItemListResponse>> GetCountryList()
        {
            var data = await _itemListService.GetCountryList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetCompanyList()
        {
            var data = await _itemListService.GetCompanyList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetDepartmentList()
        {
            var data = await _itemListService.GetDepartmentList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetDesignationList()
        {
            var data = await _itemListService.GetDesignationList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetSectionList()
        {
            var data = await _itemListService.GetSectionList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetLocationList()
        {
            var data = await _itemListService.GetLocationList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetStateList()
        {
            var data = await _itemListService.GetStateList();
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }

        public async Task<IEnumerable<ItemListResponse>> GetGenericListByType(string listtype)
        {
            var data = await _itemListService.GetGenericListByType(listtype);
            var mappedData = _mapper.Map<IEnumerable<ItemListResponse>>(data);
            return mappedData;
        }
    }
}
