using ApplicationGate.Entities;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using System;
using System.Collections.Generic;
using System.Text;
namespace ApplicationGate.DtoMapping
{
    public class CompanyInfoProfile:Profile
    {
        public CompanyInfoProfile()
        {
            CreateMap<CompanyInfo, CompanyInfoDto>().ReverseMap();
        }
    }
}
