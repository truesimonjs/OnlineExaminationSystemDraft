using System.ComponentModel.DataAnnotations;

namespace OnlineExaminationSystemDraft
{
    public class FullfillsPasswordReqAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            
            string? val = value as string;
            if (val == null) return false;
            bool hasUpperCase = false;
            bool hasLowerCase = false;
            bool hasNumber = false;
            for (int i = 0; i < val.Length; i++)
            {
                hasUpperCase = hasUpperCase || char.IsUpper(val[i]);
                hasLowerCase = hasLowerCase || char.IsLower(val[i]);
                hasNumber = hasNumber || char.IsNumber(val[i]);
            }
            bool isValid = hasUpperCase && hasLowerCase && hasNumber;
            return isValid;
        }
    }
}
