using Autodesk.Revit.DB.Electrical;

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace LinkSelection.Validation
{
    public class ValidationID :ValidationRule
    {
        /// <summary>
        /// This is validation used to validate that the user input is valid 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="cultureInfo"></param>
        /// <returns></returns>
          
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {   //I don't need this as I have a validation on Command but I tried it to learn it and also it add error message tooltip
            string ID = (value ?? "").ToString();
            if (!string.IsNullOrEmpty(ID) && ID.Length >= 5 &&
                   int.TryParse(ID, out _)){
                return ValidationResult.ValidResult;

            }
            return new ValidationResult(false,"Invalid");
        }
    }
}
