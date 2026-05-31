using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessModelLayer.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace BaseApplication.ItemList
{
    public class Item_ListProfile:Profile
    {
        public Item_ListProfile()
        {
            CreateMap<ItemListTableDto, ItemListResponse>()
                .ForMember(m => m.id, opt => opt.MapFrom(dt => dt.Item))
                .ForMember(m => m.Name, opt => opt.MapFrom(dt => dt.ItemDescription));
            //CreateMap<IEnumerable<ItemListTableDto>, IEnumerable<ItemListResponse>>();
        }
    }
}
