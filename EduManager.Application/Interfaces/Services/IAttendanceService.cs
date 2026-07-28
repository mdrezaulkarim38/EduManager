using EduManager.Application.DTOs;

namespace EduManager.Application.Interfaces.Services
{
    public interface IAttendanceService
    {
        Task<IEnumerable<AttendanceDto>> GetAllAsync();
        Task<IEnumerable<AttendanceDto>> GetByStudentIdAsync(Guid studentId);
        Task<IEnumerable<AttendanceDto>> GetByDateAsync(DateTime date);
        Task CreateAsync(CreateAttendanceDto attendanceDto);
    }
}
