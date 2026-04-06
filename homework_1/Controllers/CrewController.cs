using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using homework_1.Models;
using Microsoft.AspNetCore.Mvc;

namespace homework_1.Controllers;

public class CrewController: Controller
{
    
    private static readonly  List<Astronaut> Astronauts = [
        new (){Name = "Steve",Specializations = ["Biologist", "Physician"], Bio = "Stranger"},
        new (){Name = "John",Specializations = ["Footballer", "Alchemist"], Bio = "Homelander"},
        new (){Name = "Dave",Specializations = ["Alchemist", "Biologist"], Bio = "Therapist"},
        new (){Name = "Bob",Specializations = ["Physician", "Footballer"], Bio = "Dancer"}];
    
    public IActionResult List()
    {
        return View(Astronauts);
    }

    public IActionResult Details(string name)
    {
        var astro = Astronauts.FirstOrDefault(a => a.Name.Equals(name, System.StringComparison.OrdinalIgnoreCase));
        if (astro == null)
            return NotFound($"Астронавт с именем '{name}' не найден.");

        return View(astro);
    }
}