using TEST.Models;
using TEST.ViewModel;

namespace TEST.Service
{
    public interface IInvigilatorService
    {
        List<StudentModel> GetActiveStudentsBasic();


        List<StudentMarkModel> GetStudentMarksByStudentId(int studentId);



        StudentEditViewModel GetMarksForEdit(int studentId);
        void UpdateStudentMarks(StudentEditViewModel model);

    }
}
