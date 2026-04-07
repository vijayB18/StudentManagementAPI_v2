using StudentManagementAPI_v2.Models;

namespace StudentManagementAPI_v2.Repositories
{
    public interface IStudentRepository
    {
        Task<IEnumerable<Student>> GetAll();
        Task<Student> Add(Student student);
        Task<Student> Update(Student student);
        Task<bool> Delete(int id);
    }
}