using TEST.Models;
using TEST.Repository;
using TEST.ViewModel;

namespace TEST.Service
{
    public class InvigilatorServiceImpl: IInvigilatorService
    {

        private readonly IInvigilatorRepo _invigilatorRepo;

        public InvigilatorServiceImpl(IInvigilatorRepo invigilatorRepo)
        {
            _invigilatorRepo = invigilatorRepo;
        }

        public List<StudentModel> GetActiveStudentsBasic()
        {
            return _invigilatorRepo.GetActiveStudentsBasic();


        }
        public List<StudentMarkModel> GetStudentMarksByStudentId(int studentId)
        {
            return _invigilatorRepo.GetStudentMarksByStudentId(studentId);
        }



        public StudentEditViewModel GetMarksForEdit(int studentId)
        {
            return _invigilatorRepo.GetMarksForEdit(studentId);
        }

        public void UpdateStudentMarks(StudentEditViewModel model)
        {
            _invigilatorRepo.UpdateStudentMarks(model);
        }


    }
}
