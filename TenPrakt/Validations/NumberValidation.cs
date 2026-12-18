using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Controls;

namespace TenPrakt.Validations
{
     class NumberValidation : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input =(value ??"").ToString().Trim();

            if (int.TryParse(input, out int number))
            {
               
                return new ValidationResult(false, "не является числом"); 
            }
            return ValidationResult.ValidResult;
        }
    }
}
