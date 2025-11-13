
using dz8.Enums;
using System;

namespace dz8.Classes
{
    internal class TheTask
    {
        public readonly string description;
        DateTime deadLine;
        public readonly Person teamLead; //инициатор задачи
        public Person employee;
        public TaskStatus status;
        public Report report;

        public TheTask(string description, DateTime deadLine, Person teamLead, Person employee, TaskStatus status, Report report)
        {
            this.description = description;
            this.deadLine = deadLine;
            this.teamLead = teamLead;
            this.employee = employee;
            this.status = status;
            this.report = report;
        }

        public static void PrintTaskInfo(TheTask task)
        {
            Console.WriteLine($"Описание задачи:{task.description}  \nВыполнить до:{task.deadLine}  \nИсполнитель:{task.employee.name} \nСтатус задачи:{task.status}");
        }
    }
}
