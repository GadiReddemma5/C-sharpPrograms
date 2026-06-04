using System;
using System.Collections.Generic;

class Student
{
    public string Name;
    public int Marks;

    public Student(string name, int marks)
    {
        Name=name;
        Marks=marks;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students=new List<Student>();

        Func<Student, bool> isTopPerformer = s => s.Marks >= 75;

        while (true)
        {
            Console.WriteLine("\n===== Student Performance Dashboard =====");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Show All Students");
            Console.WriteLine("3. Show Top Performers");
            Console.WriteLine("4. Exit");

            Console.Write("Enter Choice: ");
            string choice=Console.ReadLine();

            switch (choice)
            {
                case "1":

                    Console.Write("Enter Student Name: ");
                    string name = Console.ReadLine();

                    int marks;

                    while (true)
                    {
                        Console.Write("Enter Marks: ");

                        if (int.TryParse(Console.ReadLine(), out marks))
                        {
                            break;
                        }

                        Console.WriteLine("Please enter valid numeric marks.");
                    }

                    Student student = new Student(name, marks);
                    students.Add(student);

                    Console.WriteLine("Student Added Successfully.");
                    break;

                case "2":

                    if (students.Count == 0)
                    {
                        Console.WriteLine("No Students Available.");
                    }
                    else
                    {
                        Console.WriteLine("\nStudent List:");

                        foreach (Student s in students)
                        {
                            Console.WriteLine("Name: " + s.Name +
                                              ", Marks: " + s.Marks);
                        }
                    }

                    break;

                case "3":

                    if (students.Count == 0)
                    {
                        Console.WriteLine("No Students Available.");
                    }
                    else
                    {
                        Console.WriteLine("\nTop Performers:");

                        foreach (Student s in students)
                        {
                            if (isTopPerformer(s))
                            {
                                Console.WriteLine("Name: " + s.Name +
                                                  ", Marks: " + s.Marks);
                            }
                        }
                    }

                    break;

                case "4":
                    return;

                default:
                    Console.WriteLine("Invalid Choice!");
                    break;
            }
        }
    }
}