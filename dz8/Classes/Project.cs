
using dz8.Enums;
using System;
using System.Collections.Generic;

namespace dz8.Classes
{
    internal class Project
    {
        public readonly string description;
        DateTime deadLine;
        public readonly Person client;
        Person teamLead;
        public List<TheTask> tasks;
        public ProjectStatus status;

        public Project(string description, DateTime deadLine, Person client, Person teamLead, List<TheTask> tasks, ProjectStatus status)
        {
            this.description = description; 
            this.deadLine = deadLine;
            this.client = client;
            this.teamLead = teamLead;
            this.tasks = tasks;
            this.status = status;
        }

        public static void PrintProjectInfo(Project project)
        {
            Console.WriteLine($"Описание проекта: {project.description} \nСдать до: {project.deadLine} \nЗаказчик: {project.client.name} \nTeamlead: {project.teamLead.name} \nСтатус проекта: {project.status}");
        }
    }
}
