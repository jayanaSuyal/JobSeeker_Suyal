using System.ComponentModel.DataAnnotations;

namespace JobSeeker_Suyal.Models.Enums;

public enum JobType
{
    [Display(Name = "Full time")]
    FullTime = 0,

    [Display(Name = "Part time")]
    PartTime = 1,

    [Display(Name = "Contract")]
    Contract = 2,

    [Display(Name = "Internship")]
    Internship = 3,

    [Display(Name = "Remote")]
    Remote = 4,

    [Display(Name = "Temporary")]
    Temporary = 5
}
