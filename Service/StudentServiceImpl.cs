using TEST.Models;
using TEST.Repository;

namespace TEST.Service
{
    public class StudentServiceImpl: IStudentService
    {

        private readonly IStudentRepo _studentRepo;

        public StudentServiceImpl(IStudentRepo studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public List<StudentMarkModel> GetStudentMarksByStudentId(int studentId)
        {
            return _studentRepo.GetStudentMarksByStudentId(studentId);
        }
    }
}