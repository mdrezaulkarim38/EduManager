using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentService> _logger;

        public StudentService(IStudentRepository studentRepository, ILogger<StudentService> logger)
        {
            _studentRepository = studentRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            var students = await _studentRepository.GetAllAsync();
            return students.Select(s => new StudentDto
            {
                Id = s.Id,
                FullName = s.User.FullName,
                Email = s.User.Email,
                Phone = s.User.Phone,
                Address = s.User.Address,
                StudentIdNumber = s.StudentIdNumber,
                ParentName = s.ParentName,
                ParentPhone = s.ParentPhone,
                ClassName = s.SchoolClass?.Name,
                ClassId = s.ClassId
            });
        }

        public async Task<StudentDto?> GetByIdAsync(Guid id)
        {
            var s = await _studentRepository.GetByIdAsync(id);
            if (s == null) return null;

            return new StudentDto
            {
                Id = s.Id,
                FullName = s.User.FullName,
                Email = s.User.Email,
                Phone = s.User.Phone,
                Address = s.User.Address,
                StudentIdNumber = s.StudentIdNumber,
                ParentName = s.ParentName,
                ParentPhone = s.ParentPhone,
                ClassName = s.SchoolClass?.Name,
                ClassId = s.ClassId
            };
        }

        public async Task AddAsync(StudentDto studentDto)
        {
            // handled via AuthService registration
            await Task.CompletedTask;
        }

        public async Task UpdateAsync(StudentDto studentDto)
        {
            var student = await _studentRepository.GetByIdAsync(studentDto.Id);
            if (student != null) await _studentRepository.UpdateAsync(student);
        }

        public async Task DeleteAsync(Guid id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student != null) await _studentRepository.DeleteAsync(student);
        }
    }
}
