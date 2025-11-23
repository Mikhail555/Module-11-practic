using System;
using System.Collections.Generic;
using System.Linq;


// пользователь
abstract class User
{
    public int Id;
    public string Name;
}


class Student : User
{
    public List<Course> Courses = new();
    public void RegisterCourse(Course c)
    {
        if (!Courses.Contains(c))
        {
            Courses.Add(c);
            c.Students.Add(this);
        }
    }
    public void ViewGrades()
    {
        foreach (var c in Courses)
        {
            var grade = c.Exams.SelectMany(e => e.Grades)
                .FirstOrDefault(g => g.Student == this);
            Console.WriteLine($"{c.Title}: {grade?.Value ?? "No grade"}");
        }
    }
}


class Teacher : User
{
    public string Position;
    public List<Course> Courses = new();
    public void ConductClass(Course c) => Console.WriteLine($"{Name} conducts {c.Title}");
    public void AssignGrade(Student s, Exam e, string value)
    {
        e.Grades.Add(new Grade { Student = s, Value = value });
    }
}


class Admin : User
{
    public void AddCourseToDepartment(Course c, Department d) => d.AddCourse(c);
    public void AddTeacherToDepartment(Teacher t, Department d) => d.AddTeacher(t);
}


class University
{
    public string Name;
    public List<Faculty> Faculties = new();
    public void AddFaculty(Faculty f) => Faculties.Add(f);
}

class Faculty
{
    public string Name;
    public List<Department> Departments = new();
    public void AddDepartment(Department d) => Departments.Add(d);
}

class Department
{
    public string Name;
    public List<Teacher> Teachers = new();
    public List<Course> Courses = new();
    public void AddTeacher(Teacher t) => Teachers.Add(t);
    public void AddCourse(Course c) => Courses.Add(c);
}

class Course
{
    public string Title;
    public Department Department;
    public List<Student> Students = new();
    public List<Exam> Exams = new();
}

class Exam
{
    public Course Course;
    public DateTime Date;
    public List<Grade> Grades = new();
}

class Grade
{
    public Student Student;
    public string Value;
}

// банкинг

class Client
{
    public int Id;
    public string Name;
    public List<Account> Accounts = new();
    public void ViewAccounts()
    {
        foreach (var acc in Accounts)
            Console.WriteLine($"{acc.Number} : {acc.Balance} USD");
    }
}

class Account
{
    public string Number;
    public double Balance;
    public void Deposit(double amount) => Balance += amount;
    public void Withdraw(double amount)
    {
        if (Balance >= amount) Balance -= amount;
        else Console.WriteLine("Недостаточно средств");
    }
}

class PaymentGateway
{
    public void Transfer(Account from, Account to, double amount)
    {
        if (from.Balance >= amount)
        {
            from.Withdraw(amount);
            to.Deposit(amount);
            Console.WriteLine($"Перевод {amount} USD выполнен");
        }
        else Console.WriteLine("Ошибка: недостаточно средств");
    }
}

// авторизация
class AuthService
{
    private Dictionary<string, string> users = new(); 
    public bool Register(string login, string password)
    {
        if (!users.ContainsKey(login))
        {
            users[login] = password;
            return true;
        }
        return false;
    }
    public bool Login(string login, string password)
    {
        return users.ContainsKey(login) && users[login] == password;
    }
}

class NotificationService
{
    public void Notify(string message) => Console.WriteLine($"[Уведомление]: {message}");
}

class BankingSystem
{
    public AuthService Auth = new();
    public PaymentGateway Payment = new();
    public NotificationService Notifier = new();
}

// мэйн

class Program
{
    static void Main()
    {
        
        var uni = new University { Name = "Университет" };
        var fac = new Faculty { Name = "Факультет ИТ" };
        uni.AddFaculty(fac);
        var dep = new Department { Name = "Кафедра Программирования" };
        fac.AddDepartment(dep);

        var teacher = new Teacher { Id = 1, Name = "Ник Р.И.", Position = "Лектор" };
        dep.AddTeacher(teacher);

        var student = new Student { Id = 1, Name = "Мэган Б.Г." };
        var course = new Course { Title = "C# Programming", Department = dep };
        dep.AddCourse(course);

        student.RegisterCourse(course);

        var exam = new Exam { Course = course, Date = DateTime.Today };
        course.Exams.Add(exam);

        teacher.AssignGrade(student, exam, "A");

        Console.WriteLine(" Университет: успеваемость студента ");
        student.ViewGrades();

        
        var bank = new BankingSystem();
        bank.Auth.Register("client1", "aaa123");

        if (bank.Auth.Login("client1", "aaa123"))
            Console.WriteLine("Авторизация успешна");

        var clientA = new Client { Id = 1, Name = "Мэган Б.Г." };
        var clientB = new Client { Id = 2, Name = "Ник Р.И." };

        var accA = new Account { Number = "123", Balance = 500 };
        var accB = new Account { Number = "456", Balance = 200 };

        clientA.Accounts.Add(accA);
        clientB.Accounts.Add(accB);

        clientA.ViewAccounts();
        clientB.ViewAccounts();

        bank.Payment.Transfer(accA, accB, 150);

        clientA.ViewAccounts();
        clientB.ViewAccounts();

        bank.Notifier.Notify("Перевод завершён");
    }
}


// Вывод

// методы регистрации на курсы и выставления оценок

// онлайн банкинг через банкинг систем

// функции двух систем работают через мэйн