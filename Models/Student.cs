using HW7.Resources;
using System.ComponentModel.DataAnnotations;

namespace HW7
{
    public class Student
    {
        public int Id { get; set; }

        // тексти для відображення полів будуть братися з SharedResources !!!
        [Display(ResourceType = typeof(SharedResources), Name = nameof(SharedResources.Name))]
        public string? Name { get; set; }

        [Display(ResourceType = typeof(SharedResources), Name = nameof(SharedResources.Surname))]
        public string? Surname { get; set; }

        [Display(ResourceType = typeof(SharedResources), Name = nameof(SharedResources.Age))]
        public int Age { get; set; }

        [Display(ResourceType = typeof(SharedResources), Name = nameof(SharedResources.GPA))]
        public double GPA { get; set; }
    }
}