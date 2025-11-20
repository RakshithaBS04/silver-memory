using System.ComponentModel.DataAnnotations;

namespace SchoolFeeManagementAPI.Utilities
{
    public class AgeAppropriateForClassAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            return true; 
        }
    }

    public static class AgeValidator
    {
        public static bool IsAgeAppropriateForClass(DateTime dateOfBirth, int classLevel)
        {
            var age = CalculateAge(dateOfBirth);
            
            return classLevel switch
            {
                1 => age >= 5 && age <= 7,   
                2 => age >= 6 && age <= 8,   
                3 => age >= 7 && age <= 9,   
                4 => age >= 8 && age <= 10, 
                5 => age >= 9 && age <= 11,  
                6 => age >= 10 && age <= 12,
                7 => age >= 11 && age <= 13, 
                8 => age >= 12 && age <= 14, 
                9 => age >= 13 && age <= 15, 
                10 => age >= 14 && age <= 16, 
                11 => age >= 15 && age <= 17, 
                12 => age >= 16 && age <= 18, 
                _ => false
            };
        }

        public static int CalculateAge(DateTime dateOfBirth)
        {
            var today = DateTime.Today;
            var age = today.Year - dateOfBirth.Year;
            if (dateOfBirth.Date > today.AddYears(-age)) age--;
            return age;
        }

        public static string GetExpectedAgeRange(int classLevel)
        {
            return classLevel switch
            {
                1 => "5-7 years",
                2 => "6-8 years", 
                3 => "7-9 years",
                4 => "8-10 years",
                5 => "9-11 years",
                6 => "10-12 years",
                7 => "11-13 years",
                8 => "12-14 years",
                9 => "13-15 years",
                10 => "14-16 years",
                11 => "15-17 years",
                12 => "16-18 years",
                _ => "Invalid class"
            };
        }
    }
}