using System.ComponentModel.DataAnnotations;

namespace TOEICWED.Users.Dto;

public class ChangeUserLanguageDto
{
    [Required]
    public string LanguageName { get; set; }
}