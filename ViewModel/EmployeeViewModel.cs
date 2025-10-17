using AutoMapper;
using BlazorDemo.Domain.Models;
using BlazorDemo.Server;
using BlazorDemo.Server.IServices;
using BlazorDemo.Shared.DTOs;
using BlazorDemo.Shared.Model;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace BlazorDemo.Shared.ViewModels
{
    public partial class EmployeeViewModel : ViewModelBase
    {
        private readonly IEmployeeService _employeeService;
        private readonly IMapper _mapper;

        [ObservableProperty]
        private ObservableCollection<EmployeeModel> employees = new();

        public EmployeeViewModel(IEmployeeService employeeService, IMapper mapper)
        {
            _employeeService = employeeService;
            _mapper = mapper;
        }

        public override async Task LoadAsync()
        {
            try
            {
                var result = _employeeService.GetAllEmployees();
                if (result == null)
                {
                    
                    return;
                }

                List<EmployeeModel> employeeModelData = _mapper.Map<List<EmployeeModel>>(result);
                Employees = new ObservableCollection<EmployeeModel>(employeeModelData);
            }
            catch (Exception ex)
            {  
            }
        }
    }
}
