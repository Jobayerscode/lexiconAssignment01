using System;
using System.Collections.Generic;

var employees = new List<Employee>();

while (true)
{
    Console.WriteLine("To add employee press 1, To list all employees press 2, To delete an employee press 3");
    var input = Console.ReadLine();

    if (input == "1")
    {
        Console.Write("Enter employee name: ");
        var name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty");
            continue;
        }

        Console.Write("Enter employee salary: ");
        if (decimal.TryParse(Console.ReadLine(), out var salary))
        {
            try
            {
                var emp = new Employee(name, salary);
                employees.Add(emp);
                Console.WriteLine("Employee added.");
            }
            catch (Exception err)
            {
                Console.WriteLine($"Error: {err.Message}");
            }
        }
        else
        {
            Console.WriteLine("Please enter a number.");
        }
    }
    else if (input == "2")
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees found.");
        }
        else
        {
            Console.WriteLine("Employees:");
            foreach (var employee in employees)
            {
                Console.WriteLine($"{employee.GetName()} salary is {employee.GetSalary()}");
            }
        }
    }
    else if (input == "3")
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("Nothing to delete.");
            continue;
        }

        Console.WriteLine("Employees:");
        for (int i = 0; i < employees.Count; i++)
        {
            Console.WriteLine($"{i + 1}: {employees[i].GetName()} salary is {employees[i].GetSalary()}");
        }

        Console.Write("Employee to delete number ");
        if (int.TryParse(Console.ReadLine(), out int index))
        {
            if (index >= 1 && index <= employees.Count)
            {
                var emp = employees[index - 1];
                employees.RemoveAt(index - 1);
                Console.WriteLine($"{emp.GetName()} has been deleted.");
            }
            else
            {
            Console.WriteLine("Invalid selection.");
            }   
        }
        
    }
    else
    {
        Console.WriteLine("Please try again.");
    }

    Console.WriteLine();
}

