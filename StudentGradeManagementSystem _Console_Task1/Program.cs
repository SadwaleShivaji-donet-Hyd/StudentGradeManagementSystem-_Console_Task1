using StudentGradeManagementSystem__Console_Task1;
using System.Transactions;

internal class Program
{
    static List<Student> Students = new List<Student>()
        {
            new Student{Id=1,Name="Srini",Grades= new Dictionary<string, int>{{"s1",34},{"s2",56},{"s3",67}}},
            new Student{Id=4,Name="Avi",Grades=new Dictionary<string, int>{{"s1",94},{"s2",56},{"s3",47}}},
            new Student{Id=2,Name="Abhi",Grades=new Dictionary<string, int>{{"s1",84},{"s2",96},{"s3",97}}},
            new Student{Id=3,Name="SAm",Grades=new Dictionary < string, int > { { "s1", 49 }, { "s2", 60 }, { "s3", 97 } }},

        };

    private static void Main(string[] args)
    {
      
        while (true)
        {
            Console.WriteLine("select the options");
            Console.WriteLine("1.Add Student");
            Console.WriteLine("2.Update Student");
            Console.WriteLine("3.Top 3  Student By Id");
            Console.WriteLine("4.View All Student");
            Console.WriteLine("5. Exit");
            Console.WriteLine("Enter your Options");
            int ch = Convert.ToInt32(Console.ReadLine());
            switch (ch)
            {
                case 1: AddStudent(); break;
                case 2: Console.WriteLine("Enter the id to update");
                    int id = Convert.ToInt32(Console.ReadLine());
                    UpdateStudent(id); break;
                case 3:
                    GetTopStudent(); break;
                case 4: GetAllStudent(); break;
                case 5: Environment.Exit(0);    break;

            }
        }


        }

    private static void GetAllStudent()
    {
        foreach (var item in Students)
        {
            Console.WriteLine("\n");
            Console.WriteLine(item.Id);
            Console.WriteLine(item.Name);
            Console.WriteLine("Printing Grades");
            Console.WriteLine("s1:"+item.Grades["s1"]);
            Console.WriteLine("s2:" + item.Grades["s2"]);
            Console.WriteLine("s3:" + item.Grades["s3"]);
            Console.WriteLine("Average:" + item.CalculateAverage());
        }
    }

    private static void GetTopStudent()
    {
       var topstudents= Students.OrderByDescending(student=>student.CalculateAverage()).Take(3).ToList();
        Console.WriteLine("Printing top 3 Student \n");
        foreach (var student in topstudents)
        {
            Console.WriteLine("Student Name:" + student.Name); Console.WriteLine("Student Id :" + student.Id);
            Console.WriteLine("Printing Grades");
            Console.WriteLine("s1:" + student.Grades["s1"]);
            Console.WriteLine("s2:" + student.Grades["s2"]);
            Console.WriteLine("s3:" + student.Grades["s3"]);
            Console.WriteLine("Average:" + student.CalculateAverage());
            Console.WriteLine("\n");
        }

        }

    private static void UpdateStudent(int id)
    {
        // Console.WriteLine("Enter the id u want to update");
        var student = Students.Find(x => x.Id == id);
        if (student != null)
        {
            Console.WriteLine("Enter s1 marks");
            int s1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter s2 marks");
            int s2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter s3 marks");
            int s3 = Convert.ToInt32(Console.ReadLine());
            student.Grades["s1"] = s1;
            student.Grades["s2"] = s2;
            student.Grades["s3"] = s3;
            Console.WriteLine("Grades Updates Successfully");
   }
        Console.WriteLine("id not found");
    }

    private static int MaxId()
    {
        return Students.Count + 1;
    }
    private static void AddStudent()
    {
       
        Console.WriteLine("Enter Student Name");
        string Name = Console.ReadLine();
        Console.WriteLine("Enter s1 marks");
        int s1=Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter s2 marks");
        int s2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter s3 marks");
        int s3 = Convert.ToInt32(Console.ReadLine());


        var student = new Student() { Id = MaxId(), Name = Name, Grades = { {"s1",s1 }, { "s2",s2}, { "s3",s3} } };
        Students.Add(student);
        Console.WriteLine("Student Added Successfully");
    }
}