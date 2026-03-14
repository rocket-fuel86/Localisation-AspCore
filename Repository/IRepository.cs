using HW7;

public interface IRepository
{
    Task<List<Student>> GetStudentList();
    Task<Student?> GetStudent(int id);
    Task Create(Student c);
    void Update(Student c);
    Task Delete(int id);
    Task Save();
}