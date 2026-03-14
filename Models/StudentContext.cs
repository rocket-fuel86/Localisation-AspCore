using Microsoft.EntityFrameworkCore;

namespace HW7
{
    public class StudentContext : DbContext 
    {
        public DbSet<Student> Students { get; set; }
        public StudentContext(DbContextOptions<StudentContext> options) 
           : base(options) 
        {
            if (Database.EnsureCreated())
            {
                Students?.Add(new Student { Name = "Руслан", Surname = "Мельник", Age = 20, GPA = 10.5 });
                Students?.Add(new Student { Name = "Максим", Surname = "Шевченко", Age = 23, GPA = 11.5 }); 
                Students?.Add(new Student { Name = "Денис", Surname = "Коваленко", Age = 25, GPA = 12 }); 
                Students?.Add(new Student { Name = "Марія", Surname = "Бондаренко", Age = 22, GPA = 9.5 });
                Students?.Add(new Student { Name = "Софія", Surname = "Ткаченко", Age = 24, GPA = 11.2 });
                SaveChanges();
            }
        }
    }
}