using TEST.Models;
using TEST.ViewModel;

namespace TEST.Repository
{
    public interface IInvigilatorRepo
    {


        //to get the basic  details of student in a table  format 
        List<StudentModel> GetActiveStudentsBasic();

        // to view mark of student by id 
        List<StudentMarkModel> GetStudentMarksByStudentId(int studentId);


        StudentEditViewModel GetMarksForEdit(int studentId);
        void UpdateStudentMarks(StudentEditViewModel model);
    }
}
