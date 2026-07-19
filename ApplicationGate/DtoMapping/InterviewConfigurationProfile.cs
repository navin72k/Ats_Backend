using ApplicationGate.Entities;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationGate.DtoMapping
{
    public class InterviewConfigurationProfile:Profile
    {
        public InterviewConfigurationProfile()
        {
            CreateMap<InterviewConfiguration, InterviewConfigurationDTO>().ReverseMap();
        }
    }
}
