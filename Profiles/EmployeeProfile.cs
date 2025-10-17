using AutoMapper;
using BlazorDemo.Domain.Models;
using BlazorDemo.Shared.DTOs;
using BlazorDemo.Shared.Model;
namespace BlazorDemo.Profiles
{
    public class EmployeeProfile : Profile
    {
        public EmployeeProfile()
        {
            CreateMap<EmployeeDTO, EmployeeModel>().ReverseMap();
            CreateMap<EmployeeDTO, TblEmployee>().ReverseMap();
        }
    }
}
