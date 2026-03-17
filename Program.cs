using UniversityEnrollment;

class Program
{
    static void Main()
    {
        Course c1 = new OnlineCourse("C# Class", 2);
        Course c2 = new InPersonCourse("DSA", 1, "Room 101");
        Course c3 = new LabCourse("CS Lab", 2, false);
        Console.WriteLine("---------------Enrolling Students in Online Course---------------");
        //trying to enroll 3 students to check capacity validation
        for (int i = 0; i < 3; i++)
        {
            c1.EnrollStudent(GetName());
        }

        Console.WriteLine("\n---------------Enrolling Students in InPerson Course---------------");
        //trying to enroll 2 students to check capacity validation

        for (int i = 0; i < 2; i++)
        {
            c2.EnrollStudent(GetName());
        }

        Console.WriteLine("\n---------------Enrolling Students in Lab---------------");

        c3.EnrollStudent(GetName());
    }

    static string GetName()
    {
        while (true)
        {
            Console.Write("Enter student name: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Name is empty");
            }
            else
            {
                return name;
            }
        }
    }

}