using AutoMapper;
using BusinessModelLayer.EntityDto;
using System;
using System.Collections.Generic;
using System.Text;
using ApplicationGate.Entities;

namespace ApplicationGate.DtoMapping
{
    public class SectionProfile:Profile
    {
        public SectionProfile()
        {
            CreateMap<Section, SectionDto>().ReverseMap();
        }
    }
}
