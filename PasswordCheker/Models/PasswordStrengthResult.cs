using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace PasswordCheker.Models
{
    public enum PasswordStrength
    {
        VeryWeak,
        Weak,
        Medium,
        Strong,
        VeryStrong
    }

    public class PasswordStrengthResult
    {
        public int Score { get; set; } // Rate from 0 to 100
        public PasswordStrength Strength { get; set; }
        public string Feedback { get; set; }

        public PasswordStrengthResult()
        {
            Feedback = "";
        }
    }
}
