using System;
using System.Collections.Generic;
using System.IO;

namespace ConsoleApp10
{
    delegate void StudentCheckDelegate();
    interface INameable
    {
        string Name { get; set; }
    }
    interface IShowable
    {
        void ShowInfo();
    }
    class Program
    {
        static List<Institute> institutes = new List<Institute>();

        static void Main()
        {
            Console.WriteLine("Программа для учета студентов и институтов");
            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddInstitute(); break;
                    case "2": AddCourse(); break;
                    case "3": AddGroup(); break;
                    case "4": AddSubjectToStudent(); break;
                    case "5": AddStudent(); break;
                    case "6": DeleteStudent(); break;
                    case "7": ShowAllData(); break;
                    case "8": FindBadStudents(); break;
                    case "9": Delegate(); break;
                    case "10": return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
            }
        }
        static void ShowMenu()
        {
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1. Добавить институт");
            Console.WriteLine("2. Добавить курс");
            Console.WriteLine("3. Добавить группу");
            Console.WriteLine("4. Добавить предмет студенту");
            Console.WriteLine("5. Добавить студента");
            Console.WriteLine("6. Удалить студента");
            Console.WriteLine("7. Показать все данные");
            Console.WriteLine("8. Найти студентов с 2+ двойками");
            Console.WriteLine("9. Проверить студента (делегат)");
            Console.WriteLine("10. Выход");
            Console.Write("Выберите пункт: ");
        }
        static void Delegate()
        {
            Console.WriteLine("--- Проверка студента через делегат ---");
            Student student = FindStudent(); 

            if (student != null)
            {
                StudentCheckDelegate studentChecker;
                studentChecker = student.ShowInfo;
                studentChecker += student.ShowStatus;
                studentChecker();
            }
            else
            {
                Console.WriteLine("Студент для проверки не найден.");
            }
        }
        static void AddInstitute()
        {
            Console.Write("Введите название института: ");
            string name = Console.ReadLine();
            institutes.Add(new Institute(name));
            Console.WriteLine("Институт добавлен!");
        }
        static void AddCourse()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Сначала добавьте институт!");
                return;
            }
            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + institutes[i].Name);
            }
            int instIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.Write("Введите название курса: ");
            string courseName = Console.ReadLine();
            institutes[instIndex].Courses.Add(new Course(courseName));
            Console.WriteLine("Курс добавлен!");
        }
        static void AddGroup()
        {
            if (institutes.Count == 0)
            {
                Console.WriteLine("Нет институтов!");
                return;
            }
            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + institutes[i].Name);
            }
            int instIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            List<Course> courses = institutes[instIndex].Courses;
            if (courses.Count == 0)
            {
                Console.WriteLine("В этом институте нет курсов!");
                return;
            }
            Console.WriteLine("Выберите курс:");
            for (int i = 0; i < courses.Count; i++)
            {
                Console.WriteLine((i + 1) + ". " + courses[i].Name);
            }
            int courseIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            Console.Write("Введите название группы: ");
            string groupName = Console.ReadLine();
            courses[courseIndex].Groups.Add(new Group(groupName));
            Console.WriteLine("Группа добавлена!");
        }
        static void AddStudent()
        {
            if (institutes.Count == 0) 
            { 
                Console.WriteLine("Нет институтов!");
                return; 
            }
            Console.WriteLine("Выберите институт:");
            for (int i = 0; i < institutes.Count; i++) 
            { 
                Console.WriteLine((i + 1) + ". " + institutes[i].Name);
            }
            int instIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            if (institutes[instIndex].Courses.Count == 0) 
            { Console.WriteLine("Нет курсов!"); 
                return; 
            }
            Console.WriteLine("Выберите курс:");
            for (int i = 0; i < institutes[instIndex].Courses.Count; i++) 
            {
                Console.WriteLine((i + 1) + ". " + institutes[instIndex].Courses[i].Name);
            }
            int courseIndex = Convert.ToInt32(Console.ReadLine()) - 1;
            if (institutes[instIndex].Courses[courseIndex].Groups.Count == 0) 
            { 
                Console.WriteLine("Нет групп!"); 
                return;
            }
            Console.WriteLine("Выберите группу:");
            for (int i = 0; i < institutes[instIndex].Courses[courseIndex].Groups.Count; i++) 
            { Console.WriteLine((i + 1) + ". " + institutes[instIndex].Courses[courseIndex].Groups[i].Name);
            }
            int groupIndex = Convert.ToInt32(Console.ReadLine()) - 1;

            Console.Write("Введите имя студента: ");
            string name = Console.ReadLine();
            Console.Write("Введите возраст: ");
            int age = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            institutes[instIndex].Courses[courseIndex].Groups[groupIndex].Students.Add(new Student(name, age, id));
            Console.WriteLine("Студент добавлен!");
        }
        static void AddSubjectToStudent()
        {
            Student student = FindStudent();
            if (student == null) { Console.WriteLine("Студент не найден!"); return; }
            Console.Write("Введите название нового предмета: ");
            string subjName = Console.ReadLine();
            Console.Write("Введите оценки через пробел: ");
            string[] gradeStrings = Console.ReadLine().Split(' ');
            
            List<int> grades = new List<int>();
            for (int i = 0; i < gradeStrings.Length; i++) { grades.Add(Convert.ToInt32(gradeStrings[i])); }
            student.Subjects.Add(new Subject(subjName, grades));
            Console.WriteLine("Предмет добавлен студенту!");
        }
        static void DeleteStudent()
        {
            Console.Write("Введите ID студента для удаления: ");
            int id = Convert.ToInt32(Console.ReadLine());
            foreach (var inst in institutes)
            {
                foreach (var course in inst.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        for (int i = 0; i < group.Students.Count; i++)
                        {
                            if (group.Students[i].Id == id)
                            {
                                Console.WriteLine("Студент " + group.Students[i].Name + " удален.");
                                group.Students.RemoveAt(i);
                                return;
                            }
                        }
                    }
                }
            }
            Console.WriteLine("Студент с таким ID не найден.");
        }
        static Student FindStudent()
        {
            Console.Write("Введите ID студента: ");
            int id = Convert.ToInt32(Console.ReadLine());
            foreach (var inst in institutes)
            {
                foreach (var course in inst.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        foreach (var student in group.Students)
                        {
                            if (student.Id == id)
                            {
                                return student;
                            }
                        }
                    }
                }
            }
            return null;
        }
        static void ShowAllData()
        {
            Console.WriteLine("\n========== ВСЕ ДАННЫЕ ==========");
            foreach (var inst in institutes)
            {
                Console.WriteLine("Институт: " + inst.Name);
                foreach (var course in inst.Courses)
                {
                    Console.WriteLine("  Курс: " + course.Name);
                    foreach (var group in course.Groups)
                    {
                        Console.WriteLine("    Группа: " + group.Name);
                        foreach (var student in group.Students)
                        {
                            student.ShowInfo();
                        }
                    }
                }
            }
        }
        static void FindBadStudents()
        {
            List<Student> badStudents = new List<Student>();
            foreach (var inst in institutes)
            {
                foreach (var course in inst.Courses)
                {
                    foreach (var group in course.Groups)
                    {
                        foreach (var student in group.Students)
                        {
                            int badGradesCount = 0;
                            foreach (var subject in student.Subjects)
                            {
                                foreach (var grade in subject.Grades)
                                {
                                    if (grade == 2)
                                    {
                                        badGradesCount++;
                                    }
                                }
                            }
                            if (badGradesCount >= 2)
                            {
                                bool exists = false;
                                foreach (var badStudent in badStudents)
                                {
                                    if (badStudent.Id == student.Id)
                                    {
                                        exists = true;
                                        break;
                                    }
                                }
                                if (!exists)
                                {
                                    badStudents.Add(student);
                                }
                            }
                        }
                    }
                }
            }
            if (badStudents.Count == 0)
            {
                Console.WriteLine("Студенты с двумя и более двойками не найдены.");
                return;
            }
            string content = "Студенты с 2 и более двойками:\n";
            foreach (var student in badStudents)
            {
                content += "- " + student.Name + ", ID: " + student.Id + "\n";
            }
            File.WriteAllText("bad_students.txt", content);
            Console.WriteLine("Найдено " + badStudents.Count + " студентов с 2+ двойками.");
            Console.WriteLine("Результат записан в файл bad_students.txt");
        }
    }
    class Student : INameable, IShowable
    {
        public string Name { get; set; }
        public int Age;
        public int Id;
        public List<Subject> Subjects;

        public Student(string name, int age, int id)
        {
            Name = name;
            Age = age;
            Id = id;
            Subjects = new List<Subject>();
        }
        public void ShowInfo()
        {
            Console.WriteLine($"Студент: {Name}, {Age} лет, ID: {Id}");
            foreach (var subject in Subjects)
            {
                Console.WriteLine($"Предмет: {subject.Name}, Оценки: {string.Join(", ", subject.Grades)}");
            }
        }
        public void ShowStatus()
        {
            int badGrades = 0;
            foreach (var sub in Subjects)
            {
                foreach (var g in sub.Grades)
                {
                    if (g == 2)
                    {
                        badGrades++;
                    }
                }
            }
            if (badGrades >= 2)
            {
                Console.WriteLine($"Статус: Студент {Name} - неуспевающий.");
            }
            else
            {
                Console.WriteLine($"Статус: Студент {Name} - успевающий.");
            }
        }
    }
    class Subject : INameable
    {
        public string Name { get; set; }
        public List<int> Grades;
        public Subject(string name, List<int> grades)
        {
            Name = name;
            Grades = grades;
        }
    }
    class Group : INameable
    {
        public string Name { get; set; }
        public List<Student> Students;
        public Group(string name)
        {
            Name = name;
            Students = new List<Student>();
        }
    }
    class Course : INameable
    {
        public string Name { get; set; }
        public List<Group> Groups;
        public Course(string name)
        {
            Name = name;
            Groups = new List<Group>();
        }
    }
    class Institute : INameable
    {
        public string Name { get; set; }
        public List<Course> Courses;
        public Institute(string name)
        {
            Name = name;
            Courses = new List<Course>();
        }
    }
}