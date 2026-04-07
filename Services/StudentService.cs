using StudentManagementAPI_v2.Models;
using StudentManagementAPI_v2.Repositories;

namespace StudentManagementAPI_v2.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;

        public StudentService(IStudentRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Student>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Student> Add(Student student)
        {
            return await _repo.Add(student);
        }

        public async Task<Student> Update(Student student)
        {
            return await _repo.Update(student);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }
    }
}