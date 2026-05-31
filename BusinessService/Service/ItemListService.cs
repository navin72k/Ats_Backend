using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.DbContext;
using Microsoft.EntityFrameworkCore;

namespace BusinessService.Service
{
    public class ItemListService: IitemListService
    {
        private readonly ListItemDbContext _dbContext;
        private readonly IMapper _mapper;
        public ItemListService(ListItemDbContext listItemDbContext,IMapper mapper)
        {
            _dbContext=listItemDbContext;
            _mapper=mapper;
        }
        public async Task<IEnumerable<ItemListTableDto>> GetAll()
        {
            var listitem = await _dbContext.itemLists.ToListAsync();
            var mappeddata=_mapper.Map<IEnumerable<ItemListTableDto>>(listitem);
            return mappeddata;
        }
        public async Task<IEnumerable<ItemListTableDto>> GetByListType(string listtype)
        {
            var listItem=await _dbContext.itemLists.Where(l=>l.ListType==listtype).ToListAsync();
            var mappedata = _mapper.Map<IEnumerable<ItemListTableDto>>(listItem);
            return mappedata;
        }
    }
}
