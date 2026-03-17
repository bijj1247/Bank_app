using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityEnrollment
{


    //University Course Enrollment

//Problem Statement:

//Model different types of academic courses(e.g., online, in-person, lab). The base idea of a course cannot be instantiated.
//Each course type must implement how students enroll and ensure all necessary validations are applied.


    // Abstract Course class
    abstract class Course
    {
        public string CourseName;
        public int Capacity;
        public int EnrolledStudents;

        public Course(string name, int capacity)
        {
            CourseName = name;
            Capacity = capacity;
            EnrolledStudents = 0;
        }

        // Abstract method
        public abstract void EnrollStudent(string studentName);
    }

    // Online Course extending Course class

    class OnlineCourse : Course
    {
        public OnlineCourse(string name, int capacity) : base(name, capacity) { }

        public override void EnrollStudent(string studentName)
        {
            Console.WriteLine($"\nEnrolling {studentName} in Online Course: {CourseName}");

            if (EnrolledStudents >= Capacity)
            {
                Console.WriteLine("Enrollment Failed: Course Full");
                return;
            }
            EnrolledStudents++;
            Console.WriteLine("Enrolled successfully (Online access granted)");
        }
    }

    // In-Person Course extending Course 
    class InPersonCourse : Course
    {
        public string Location;

        public InPersonCourse(string name, int capacity, string location)
            : base(name, capacity)
        {
            Location = location;
        }

        public override void EnrollStudent(string studentName)
        {
            Console.WriteLine($"\nEnrolling {studentName} in In-Person Course: {CourseName}");

            if (EnrolledStudents >= Capacity)
            {
                Console.WriteLine("Enrollment Failed: Seats Full");
                return;
            }

            EnrolledStudents++;
            Console.WriteLine($"Enrolled successfully at location: {Location}");
        }
    }

    // Lab Course
    class LabCourse : Course
    {
        public bool LabOpen;
        public LabCourse(string name, int capacity, bool LabOpen)
            : base(name, capacity)
        {
            this.LabOpen = LabOpen;
        }

        public override void EnrollStudent(string studentName)
        {
            Console.WriteLine($"\nEnrolling {studentName} in Lab Course: {CourseName}");

            if (!LabOpen)
            {
                Console.WriteLine("Access denied: Lab Closed");
                return;
            }

            if (EnrolledStudents >= Capacity)
            {
                Console.WriteLine("nrollment Failed: Lab is full");
                return;
            }

            EnrolledStudents++;
            Console.WriteLine("Enrolled successfully in lab");
        }
    }


}
