using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
namespace BaseApplication.ItemList
{
    public class ItemList
    {
        private readonly IitemListService _itemListService;
        private readonly IMapper _mapper;
        public ItemList(IitemListService itemListService,IMapper mapper)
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
    }
}
