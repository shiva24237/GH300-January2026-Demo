using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
using System.Collections.Generic;

namespace GH300Demo.Pages;

public class Employee
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? HiringDate { get; set; }
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
}

public class PrivacyModel : PageModel
{
    public List<Employee> Employees { get; set; } = new();

    public void OnGet()
    {
        var jsonPath = Path.Combine(AppContext.BaseDirectory, "sampledata.json");
        var jsonContent = System.IO.File.ReadAllText(jsonPath);
        Employees = JsonSerializer.Deserialize<List<Employee>>(jsonContent) ?? new List<Employee>();
    }
}

