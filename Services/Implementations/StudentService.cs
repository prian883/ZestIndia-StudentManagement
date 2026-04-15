using ZestIndia.StudentManagement.Models;
using ZestIndia.StudentManagement.Repositories.Interfaces;
using ZestIndia.StudentManagement.Services.Interfaces;

namespace ZestIndia.StudentManagement.Services.Implementations
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Student>> GetAllStudents()
            => await _repository.GetAllAsync();

        public async Task<Student> GetStudent(int id)
            => await _repository.GetByIdAsync(id);

        public async Task AddStudent(Student student)
            => await _repository.AddAsync(student);

        public async Task UpdateStudent(Student student)
            => await _repository.UpdateAsync(student);

        public async Task DeleteStudent(int id)
        {
            var student = await _repository.GetByIdAsync(id);
            if (student == null)
                throw new Exception("Student not found");

            await _repository.DeleteAsync(student);
        }
    }
}
