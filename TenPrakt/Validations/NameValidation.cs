using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace TenPrakt.Validations
{
     class NameValidation : ValidationRule
    {
      public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, " обязательно для заполнения");
            }

           
            if (input.Length <3)
            {

                return new ValidationResult(false, " недостаточно ");
            }


            return ValidationResult.ValidResult;
        }

    }
}