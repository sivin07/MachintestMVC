using TEST.Models;

namespace TEST.Repository
{
    public interface IStudentRepo
    {
        List<StudentMarkModel> GetStudentMarksByStudentId(int studentId);
    }
}
