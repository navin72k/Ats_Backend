using ApplicationGate.Entities;
using AutoMapper;
using BusinessModelLayer.EntityDto;
using System;
using System.Collections.Generic;
using System.Text;
namespace ApplicationGate.DtoMapping
{
    public class JobApplicationProfile :Profile
    {
        public JobApplicationProfile()
        {
            CreateMap<JobApplication, JobApplicationDto>().ReverseMap();
        }
    }
}
