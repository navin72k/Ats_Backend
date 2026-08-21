using ApplicationGate.DbContext;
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
        private readonly IInterviewConfigurationService _interviewConfigurationservice;

        public ItemListBase(IitemListService itemListService,IMapper mapper, IInterviewConfigurationService interviewConfigurationservice)
        {
            _itemListService = itemListService;
            _mapper = mapper;
            _interviewConfigurationservice = interviewConfigurationservice;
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
        public async Task<IEnumerable<ItemListResponse>>GetInterviewerListByJobId(int? jobid)
        {
            var data= await _interviewConfigurationservice.GetInterviewersByjobid(jobid);
            var UserList = await _itemListService.GetGenericListByType("User");
            var Interviewrlist=new List<ItemListResponse>();
            foreach(var item in data)
            {
                Interviewrlist.Add(new ItemListResponse
                {
                    id = item.InterviewrId.ToString(),
                    Name = UserList.FirstOrDefault(x => x.Item == item.InterviewrId.ToString())?.ItemDescription ?? "Unknown User"
                });
            }
            return Interviewrlist;
        }
    }
}
