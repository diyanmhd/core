using anas.Models;

namespace anas.Services
{
    public class StudentService: IStudentService
    {
        private readonly List<Student> _student = new List<Student>();
        public List<Student> GetAll()
        {
            return _student;
        }
        public Student GetById(int id)
        {
            return _student.FirstOrDefault(s => s.Id == id);
        }
        public void Add(Student student)
        {
            _student.Add(student);
        }
        public void Update(Student student)
        {
            var existingStudent = _student.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Age = student.Age;
            }
        }
        public void Delete(int id)
        {
            var student = _student.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                _student.Remove(student);
            }
        }
    }
}
