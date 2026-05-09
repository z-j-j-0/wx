using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WalkingTec.Mvvm.Core
{
    public enum PasswordStrength
    {
        /// <summary>
        /// 弱口令
        /// </summary>
        [Display(Name ="弱")]
        Weak = 2,
        /// <summary>
        /// 中等强度
        /// </summary>
        [Display(Name ="中")]
        Medium = 3,
        /// <summary>
        /// 强密码
        /// </summary>
        [Display(Name ="强")]
        Strong = 4,
    }

    public static class PasswordChecker
    {
        public static PasswordStrength GetPasswordStrength(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return PasswordStrength.Weak;
            }

            int score = 0;

            if (password.Length < 5)
            {
                score = 1;
            }
            else
            {
                if (password.Length >= 8)
                {
                    score++;
                }

                if (password.Any(char.IsUpper))
                {
                    score++;
                }

                if (password.Any(char.IsLower))
                {
                    score++;
                }

                if (password.Any(char.IsDigit))
                {
                    score++;
                }

                if (password.Any(ch => !char.IsLetterOrDigit(ch)))//特殊字符
                {
                    score++;
                }
            }
            if(score<3)
            {
                return PasswordStrength.Weak;
            }
            if (score == 3)
            {
                return PasswordStrength.Medium;

            }
            if (score > 3)
            {
                return PasswordStrength.Strong;
            }
            return PasswordStrength.Weak;
        }
    }
}
