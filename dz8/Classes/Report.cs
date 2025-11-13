
using System;

namespace dz8.Classes
{
    internal class Report
    {
        string description;
        DateTime date;
        Person employee;

        public Report(string description, DateTime date, Person employee)
        {
            this.description = description;
            this.date = date;
            this.employee = employee;
        }

        public static void PrintReportInfo(Report report)
        {
            Console.WriteLine($"\n{report.description} \n{report.date} \nВыполнил: {report.employee}");
        }
    }
}
