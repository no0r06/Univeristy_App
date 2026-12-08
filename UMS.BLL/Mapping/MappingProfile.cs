using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace UMS.BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Student, StudentRequestDto>();
            CreateMap<Student, StudentResponseDto>();
        }
    }
}
