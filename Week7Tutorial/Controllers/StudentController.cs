using Microsoft.AspNetCore.Mvc;
using Week7Tutorial.Models;
using System.Collections.Generic;

namespace Week7Tutorial.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult StudentInfo()
        {
            List<Student> studentList = new List<Student>()
            {
                new Student() { StudentId = 1, StudentName = "John", StudentNationality = "Australian", StudentAge = 18 },
                new Student() { StudentId = 2, StudentName = "Steve", StudentNationality = "Australian", StudentAge = 21 },
                new Student() { StudentId = 3, StudentName = "Bill", StudentNationality = "Australian", StudentAge = 25 },
                new Student() { StudentId = 4, StudentName = "Ram", StudentNationality = "Australian", StudentAge = 20 },
                new Student() { StudentId = 5, StudentName = "Ron", StudentNationality = "Australian", StudentAge = 31 },
                new Student() { StudentId = 6, StudentName = "Chris", StudentNationality = "Australian", StudentAge = 17 },
                new Student() { StudentId = 7, StudentName = "Rob", StudentNationality = "Australian", StudentAge = 19 },
                new Student() { StudentId = 8, StudentName = "David", StudentNationality = "Australian", StudentAge = 20 }
            };

            return View(studentList);
        }
    }
}