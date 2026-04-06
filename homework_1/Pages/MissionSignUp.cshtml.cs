using homework_1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace homework_1.Pages;

public class MissionSignUpModel : PageModel
{
    [BindProperty]
    public SignUpData Data { get; set; } = new();

    public bool HasSubmitted { get; set; }

    public SignUpData? LastSubmitted { get; set; }

    public IActionResult OnGet()
    {
        Data = new SignUpData();
        return Page();
    }

    public IActionResult OnPost()
    {
        // Твоя валидация (оставляем без изменений)
        if (string.IsNullOrWhiteSpace(Data.FirstName))
            ModelState.AddModelError(nameof(Data.FirstName), "Имя обязательно.");

        if (string.IsNullOrWhiteSpace(Data.LastName))
            ModelState.AddModelError(nameof(Data.LastName), "Фамилия обязательна.");

        if (string.IsNullOrWhiteSpace(Data.Email))
            ModelState.AddModelError(nameof(Data.Email), "Email обязателен.");
        else if (!Data.Email.Contains("@"))
            ModelState.AddModelError(nameof(Data.Email), "Некорректный email.");

        if (string.IsNullOrWhiteSpace(Data.PreferableSpec))
            ModelState.AddModelError(nameof(Data.PreferableSpec), "Выберите роль.");
        
        // Сохраняем копию данных формы
        LastSubmitted = new SignUpData
        {
            FirstName = Data.FirstName,
            LastName = Data.LastName,
            Email = Data.Email,
            PreferableSpec = Data.PreferableSpec
        };
        
        
        Data = new SignUpData();
        
        
        HasSubmitted = true;
        
        
        return Page();
    }
}