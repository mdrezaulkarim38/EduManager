using EduManager.Application.DTOs;
using EduManager.Application.Interfaces.Repositories;
using EduManager.Application.Interfaces.Services;
using EduManager.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace EduManager.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IGenericRepository<Attendance> _attendanceRepository;
        private readonly ILogger<AttendanceService> _logger;

        public AttendanceService(
            IGenericRepository<Attendance> attendanceRepository,
            ILogger<AttendanceService> logger)
        {
            _attendanceRepository = attendanceRepository;
            _logger = logger;
        }

        public async Task<IEnumerable<AttendanceDto>> GetAllAsync()
        {
            var records = await _attendanceRepository.GetAllAsync();
            return records.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentId = a.StudentId,
                StudentName = a.Student?.User?.FullName ?? "",
                Date = a.Date,
                Status = a.Status,
                Remarks = a.Remarks
            });
        }

        public async Task<IEnumerable<AttendanceDto>> GetByStudentIdAsync(Guid studentId)
        {
            var records = await _attendanceRepository.FindAsync(a => a.StudentId == studentId);
            return records.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentId = a.StudentId,
                StudentName = a.Student?.User?.FullName ?? "",
                Date = a.Date,
                Status = a.Status,
                Remarks = a.Remarks
            });
        }

        public async Task<IEnumerable<AttendanceDto>> GetByDateAsync(DateTime date)
        {
            var records = await _attendanceRepository.FindAsync(a => a.Date.Date == date.Date);
            return records.Select(a => new AttendanceDto
            {
                Id = a.Id,
                StudentId = a.StudentId,
                StudentName = a.Student?.User?.FullName ?? "",
                Date = a.Date,
                Status = a.Status,
                Remarks = a.Remarks
            });
        }

        public async Task CreateAsync(CreateAttendanceDto attendanceDto)
        {
            var attendance = new Attendance
            {
                StudentId = attendanceDto.StudentId,
                Date = attendanceDto.Date,
                Status = attendanceDto.Status,
                Remarks = attendanceDto.Remarks
            };

            await _attendanceRepository.AddAsync(attendance);
        }
    }
}
