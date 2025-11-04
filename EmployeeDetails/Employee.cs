using System;

public class Employee
{
    private string employeeName = "";
    private decimal employeeSalary = 0;

    public Employee(string name, decimal salary)
    {
        SetEmployeeName(name);
        SetEmployeeSalary(salary);
    }

    public void SetEmployeeName(string name)
    {
        employeeName = name;
    }

    public void SetEmployeeSalary(decimal salary)
    {
        employeeSalary = salary;
    }

    public string GetName()
    {
        return employeeName;
    }

    public decimal GetSalary()
    {
        return employeeSalary;
    }

}