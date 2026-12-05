using System.ComponentModel.DataAnnotations;

namespace FosterRoster.Features.Felines;

public enum Category
{
    Kitten = 1,
    Cat = 2,

    [Display(Description = "Nursing Kitten")]
    NursingKitten = 5,
    [Display(Description = "Nursing Cat")] NursingCat = 6
}
