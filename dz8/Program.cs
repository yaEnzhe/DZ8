
using dz8.Classes;
using System;
using System.Collections.Generic;
using static dz8.Classes.Project;
using static dz8.Classes.Report;
using static dz8.Classes.TheTask;
using static dz8.Enums.PersonRole;
using static dz8.Enums.ProjectStatus;
using static dz8.Enums.TaskStatus;

namespace dz8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person client = new Person("Ivan", Client);
            Person teamLead = new Person("Misha", TeamLead);
            Person employee1 = new Person("Sergey", Employee);
            Person employee2 = new Person("Vadim", Employee);
            Person employee3 = new Person("Petya", Employee);
            Person employee4 = new Person("Andrey", Employee);
            Person employee5 = new Person("Masha", Employee);
            Person employee6 = new Person("Katya", Employee);
            Person employee7 = new Person("Liza", Employee);
            Person employee8 = new Person("Lena", Employee);
            Person employee9 = new Person("Vasya", Employee);
            Person employee10 = new Person("Fedya", Employee);
            List<TheTask> tasks = new List<TheTask>();
            List<Report> reports = new List<Report>();
            DateTime.TryParse("26.02.2026", out DateTime date);
            Project project1 = new Project("Создание мобильной игры Brawl Stars", date, client, teamLead, tasks, IsProject);
            PrintProjectInfo(project1);
            if (project1.status == IsProject)
            {
                DateTime.TryParse("1.05.2025", out DateTime date1);
                Report report1 = new Report("План работы составлен", date1, employee1);
                TheTask task1 = new TheTask("Составить план работы", date1, teamLead, employee1, Assigned, report1);
                tasks.Add(task1);
                reports.Add(report1);

                DateTime.TryParse("1.06.2025", out DateTime date2);
                Report report2 = new Report("Список бойцов составлен", date2, employee2);
                TheTask task2 = new TheTask("Составить список бойцов", date2, teamLead, employee2, Assigned, report2);
                tasks.Add(task2);
                reports.Add(report2);

                DateTime.TryParse("15.06.2025", out DateTime date3);
                Report report3 = new Report("Система рангов описана", date3, employee3);
                TheTask task3 = new TheTask("Описать систему рангов", date3, teamLead, employee1, Assigned, report3);
                tasks.Add(task3);
                reports.Add(report3);

                DateTime.TryParse("1.07.2025", out DateTime date4);
                Report report4 = new Report("Список игровых режимов составлен", date4, employee4);
                TheTask task4 = new TheTask("Составить список игровых режимов с описанием каждого", date4, teamLead, employee4, Assigned, report4);
                tasks.Add(task4);
                reports.Add(report4);

                DateTime.TryParse("15.07.2025", out DateTime date5);
                Report report5 = new Report("Список игровых валют составлен", date5, employee5);
                TheTask task5 = new TheTask("Составить список игровых валют с описанием каждой", date5, teamLead, employee5, Assigned, report5);
                tasks.Add(task5);
                reports.Add(report5);

                DateTime.TryParse("1.08.2025", out DateTime date6);
                Report report6 = new Report("Модели бойцов созданы", date6, employee6);
                TheTask task6 = new TheTask("Создать модели бойцов", date6, teamLead, employee6, Assigned, report6);
                tasks.Add(task6);
                reports.Add(report6);

                DateTime.TryParse("15.08.2025", out DateTime date7);
                Report report7 = new Report("Карты для игровых режимов созданы", date7, employee7);
                TheTask task7 = new TheTask("Создать карты для игровых режимов", date7, teamLead, employee7, Assigned, report7);
                tasks.Add(task7);
                reports.Add(report7);

                DateTime.TryParse("1.09.2025", out DateTime date8);
                Report report8 = new Report("Звуковые эффекты созданы", date8, employee8);
                TheTask task8 = new TheTask("Создать звуковые эффекты для атак бойцов", date8, teamLead, employee8, Assigned, report8);
                tasks.Add(task8);
                reports.Add(report8);

                DateTime.TryParse("15.09.2025", out DateTime date9);
                Report report9 = new Report("Интерфейс игры разработан", date9, employee9);
                TheTask task9 = new TheTask("Разработать интерфейс игры", date9, teamLead, employee9, Assigned, report9);
                tasks.Add(task9);
                reports.Add(report9);

                DateTime.TryParse("1.10.2025", out DateTime date10);
                Report report10 = new Report("игра протестирована", date10, employee10);
                TheTask task10 = new TheTask("Протестировать игру", date10, teamLead, employee10, Assigned, report10);
                tasks.Add(task10);
                reports.Add(report10);

                project1.status = Execution;
            }
            else
            {
                Console.WriteLine("Невозможно назначить задачи");
            }
            foreach (var task in tasks)
            {
                Console.WriteLine($"\n{task.teamLead.name} назначил задачу '{task.description}' для: {task.employee.name}");
                Console.WriteLine($"Введите если: \n1 - взять, 2 - делегировать, 3 - отклонить");
                Int32.TryParse(Console.ReadLine(), out int choice);
                if (choice == 1)
                {
                    Console.WriteLine($"{task.employee.name} взял задачу");
                    task.status = InOperation;
                    PrintTaskInfo(task);
                }
                else if (choice == 2)
                {
                    Console.WriteLine($"{task.employee.name} хочет делегировать задачу");
                    Console.WriteLine($"Введите кому вы хотите делегировать задачу: ");
                    string employee = Console.ReadLine();
                    task.employee.name = employee;
                    task.status = InOperation;
                    PrintTaskInfo(task);
                }
                else if (choice == 3)
                {
                    Console.WriteLine($"{task.employee.name} отклонил задачу");
                    Console.WriteLine("Чтобы переназначить задачу введите - 1, удалить задачу - 2");
                    Int32.TryParse(Console.ReadLine(), out int choiceMisha);
                    if (choiceMisha == 1)
                    {
                        Console.WriteLine($"Введите кому вы хотите переназначить задачу: ");
                        string employeeMishaChoice = Console.ReadLine();
                        task.employee.name = employeeMishaChoice;
                        task.status = InOperation;
                        PrintTaskInfo(task);
                    }
                    else if (choice == 2)
                    {
                        tasks.Remove(task);
                        Console.WriteLine("Задача удалена");
                    }
                    else
                    {
                        Console.WriteLine("Выберите из предложенных вариантов");
                    }
                }
                else
                {
                    Console.WriteLine("Выберите из предложенных вариантов");
                }
            }

            for (int k = 0; k < reports.Count; k++)
            {
                tasks[k].status = Review;
            }
            List<int> choicesIvan = new List<int>();
            foreach (Report report in reports)
            {
                
                Console.WriteLine($"Пришёл отчет на проверку для {project1.client}");
                PrintReportInfo(report);
                Console.WriteLine("Введите 1 - утвердить, 2 - вернуть на доработку");
                Int32.TryParse(Console.ReadLine(),out int choiceIvan);
                if (choiceIvan == 1)
                {
                    Console.WriteLine("Отчет утвержден");
                    choicesIvan.Add(choiceIvan);
                }
                else if (choiceIvan == 2)
                {
                    Console.WriteLine("Задача возвращена на доработку");
                    choicesIvan.Add(choiceIvan);
                }
            }
            List<TheTask> completedTasks = new List<TheTask>();
            for (int i = 0; i<10; i++)
            {
                if (choicesIvan[i] == 1)
                {
                    tasks[i].status = Completed;
                    completedTasks.Add(tasks[i]);
                }
                else if (choicesIvan[i]==2)
                {
                    tasks[i].status = InOperation;
                }
            }
            if (completedTasks.Count == 10)
            {
                project1.status = Closed;
                Console.WriteLine($"\nПроект '{project1.description}' завершен!");
            }
        }
    }
}
