using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using UMS.BLL.ApiResults;
using UMS.BLL.Dto;
using UMS.DAL.Repositories;

namespace UMS.BLL.Services
{
    public class StudentService : IStudentService
    {
        public IStudentRepository studentRepository;
        private readonly IMapper _mapper;

        public StudentService(IStudentRepository studentRepository, IMapper mapper)
        {
            this.studentRepository = studentRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse> GetAllStudents()
        {
            var response = new ApiResponse();
            var students = await studentRepository.GetAllStudents();

            List<StudentResponseDto> studentResponseDtos = new List<StudentResponseDto>();
            
            var studentResponse = _mapper.Map<IEnumerable<StudentResponseDto>>(students);

            if(studentResponse.ToList().Count == 0)
            {
                response.Status = ApiResponseCode.NoContent;
                response.Message = "No students found.";
            } else
            {
                response.Data = studentResponse;
            }


            return response;

        }

        public async Task<ApiResponse> GetStudentById(int id)
        {
            var response = new ApiResponse();
            var student = await studentRepository.GetStudentById(id);

            List<StudentResponseDto> studentResponseDtos = new List<StudentResponseDto>();

            var studentResponse = _mapper.Map<StudentResponseDto>(student);

            if (studentResponse == null)
            {
                response.Status = ApiResponseCode.NotFound;
                response.Message = "this student is not found.";
            }
            else
            {
                response.Data = studentResponse;
            }


            return response;

        }

        public async Task<ApiResponse> AddStudent(StudentRequestDto studentRequestDto)
        {
            var response = new ApiResponse();

            var student = _mapper.Map<UMS.DAL.Models.Student>(studentRequestDto);
            var createdStudent = await studentRepository.AddStudent(student);
            var studentResponse = _mapper.Map<StudentResponseDto>(createdStudent);

            response.Data = studentResponse;
            response.Status = ApiResponseCode.Created;

            return response;
        }
    }
}
