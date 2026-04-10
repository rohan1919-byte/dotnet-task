public interface IStudentRepository
{
    Task<IEnumerable<Student>> GetAll();
    Task Add(Student student);
    Task Update(Student student);
    Task Delete(int id);
}