using System;
using System.Collections.Generic;
using System.Text;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Models;

namespace UMS.BLL.Services
{
    public interface IStudentService
    {
        public Task<ApiResponse> GetAllStudents();
        public Task<ApiResponse> GetStudentById(int id);
        public Task<ApiResponse> AddStudent(StudentRequestDto studentRequestDto);
    }
}
