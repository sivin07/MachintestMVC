using TEST.Models;

namespace TEST.Service
{
    public interface IStudentService
    {

        List<StudentMarkModel> GetStudentMarksByStudentId(int studentId);
    }
}
