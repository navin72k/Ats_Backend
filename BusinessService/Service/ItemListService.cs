using AutoMapper;
using BusinessModelLayer.EntityDto;
using BusinessService.IService;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.DbContext;
using Microsoft.EntityFrameworkCore;
using ApplicationGate.AdoConnection;
using System.Data;
using Microsoft.Data.SqlClient;
using ApplicationGate.Configuration;
namespace BusinessService.Service
{
    public class ItemListService: IitemListService
    {
        private readonly ListItemDbContext _dbContext;
        private readonly IMapper _mapper;
        private readonly CompanyInfoDbContext _companyInfo;
        private readonly CountryDbContext _countrylist;
        private readonly DepartmentDbContext _departmentDb;
        private readonly DesignationDbContext _designationDb;
        private readonly SectionDbContext _sectionDb;
        private readonly LocationMasterDbContext _locationDb;
        private readonly ISpExecutor _spExecutor;
        public ItemListService(ListItemDbContext listItemDbContext,IMapper mapper, CompanyInfoDbContext companyInfo, CountryDbContext countrylist
            , DepartmentDbContext departmentDbContext, DesignationDbContext designationDbContext, SectionDbContext sectionDbContext,
            LocationMasterDbContext locationMasterDbContext, ISpExecutor spExecutor)
        {
            _dbContext=listItemDbContext;
            _mapper=mapper;
            _companyInfo=companyInfo;
            _countrylist=countrylist;
            _departmentDb=departmentDbContext;
            _designationDb=designationDbContext;
            _sectionDb = sectionDbContext;
            _locationDb = locationMasterDbContext;
            _spExecutor=spExecutor;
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
        public async Task<IEnumerable<ItemListTableDto>> GetCompanyList()
        {
            var listitem = await _companyInfo.companyInfos.Select(s => new { s.ID, s.COID, s.CO_NAME }).ToListAsync();
            List<ItemListTableDto> companylist = new List<ItemListTableDto>();
            foreach (var item in listitem)
            {
                companylist.Add(new ItemListTableDto
                {
                    Id = item.ID,
                    ListType="Company",
                    Item = item.COID,
                    ItemDescription = item.CO_NAME
                });
            }
            return companylist;
        }
        public async Task<IEnumerable<ItemListTableDto>> GetCountryList()
        {
            var itemlist=await _countrylist.countries.Select(s=> new {s.id,s.ALPHA2_CODE, s.COUNTRY_NAME}).ToListAsync();
            List<ItemListTableDto> countrylists = new List<ItemListTableDto>();
            foreach (var item in itemlist)
            {
                countrylists.Add(new ItemListTableDto
                {
                    Id = item.id,
                    ListType="County",
                    Item = item.ALPHA2_CODE,
                    ItemDescription = item.COUNTRY_NAME
                });
            }
            return countrylists;
        }
        public async Task<IEnumerable<ItemListTableDto>> GetDepartmentList()
        {
            var itemlist = await _departmentDb.DepartmentSet.Select(s => new { s.id, s.DEPT_ID, s.DEPT_NAME }).ToListAsync();
            List<ItemListTableDto> departmentlist = new List<ItemListTableDto>();
            foreach (var item in itemlist)
            {
                departmentlist.Add(new ItemListTableDto
                {
                    Id = item.id,
                    ListType = "Department",
                    Item = item.DEPT_ID,
                    ItemDescription = item.DEPT_NAME
                });
            }
            return departmentlist;
        }
        public async Task<IEnumerable<ItemListTableDto>> GetDesignationList()
        {
            var itemlist=await _designationDb.designations.Select(s => new {s.Id,s.DES_Code,s.DES_NAME}).ToListAsync();
            List<ItemListTableDto> designationlist = new List<ItemListTableDto>();
            foreach (var item in itemlist)
            {
                designationlist.Add(new ItemListTableDto
                {
                    Id = item.Id,
                    ListType = "Designation",
                    Item = item.DES_Code,
                    ItemDescription = item.DES_NAME
                });
            }
            return designationlist;
        }
        public async Task<IEnumerable<ItemListTableDto>> GetSectionList()
        {
            var itemlist = await _sectionDb.sections.Select(s => new { s.Id, s.SEC_ID, s.SEC_NAME }).ToListAsync();
            List<ItemListTableDto> sectionlist = new List<ItemListTableDto>();
            foreach (var item in itemlist)
            {
                sectionlist.Add(new ItemListTableDto
                {
                    Id = item.Id,
                    ListType = "Section",
                    Item = item.SEC_ID,
                    ItemDescription = item.SEC_NAME
                });
            }
            return sectionlist;
        }

        public async Task<IEnumerable<ItemListTableDto>> GetLocationList()
        {
            var itemlist = await _locationDb.locationMasters.Select(s => new { s.id, s.LOC_CODE, s.LOC_NAME }).ToListAsync();
            List<ItemListTableDto> locationlist = new List<ItemListTableDto>();
            foreach (var item in itemlist)
            {
                locationlist.Add(new ItemListTableDto
                {
                    Id = item.id,
                    ListType = "Location",
                    Item = item.LOC_CODE,
                    ItemDescription = item.LOC_NAME
                });
            }
            return locationlist;
        }

        public async Task<IEnumerable<ItemListTableDto>> GetStateList()
        {
            var states = await _locationDb.locationMasters
                .Where(l => !string.IsNullOrEmpty(l.STATEID))
                .Select(s => s.STATEID)
                .Distinct()
                .ToListAsync();

            List<ItemListTableDto> statelist = new List<ItemListTableDto>();
            int idCounter = 1;
            foreach (var stateId in states)
            {
                statelist.Add(new ItemListTableDto
                {
                    Id = idCounter++,
                    ListType = "State",
                    Item = stateId,
                    ItemDescription = stateId
                });
            }
            return statelist;
        }

        public async Task<IEnumerable<ItemListTableDto>> GetGenericListByType(string listtype)
        {
            var cmd = new SpCommand
            {
                CommandType = CommandType.StoredProcedure,
                CommandText = Constant.Usp_ListItem
            };
            cmd.AddParameter("@ListType", listtype);
            var result=await _spExecutor.ExecuteParametrizeCommandAsync(cmd);
            var listdata=new List<ItemListTableDto>();
            if(result!=null || result.Rows.Count > 0)
            {
                foreach(DataRow item in result.Rows)
                {
                    listdata.Add(new ItemListTableDto
                    {
                        Id=item.Field<int>("id"),
                        ListType= item.Field<string>("ListType"),
                        Item=item.Field<string>("ITEM"),
                        ItemDescription=item.Field<string>("ItemDescription")
                    });
                }
                
            }
            return listdata;
        }
    }
}
