using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Data;
namespace _12pract
{
 public   class NumberHelp : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()))
                return string.Empty;
            string phone = value.ToString();
            string digits = "";
            foreach (char c in phone)
            {
                if (char.IsDigit(c))
                    digits += c;
            }

            if (digits.Length == 11)
            {
               
                string number = digits.Substring(1); 
                return $"8 ({number.Substring(0, 3)}) {number.Substring(3, 3)} {number.Substring(6, 2)} {number.Substring(8, 2)}";
            }
        
            else if (digits.Length == 10)
            {
                return $"8 ({digits.Substring(0, 3)}) {digits.Substring(3, 3)} {digits.Substring(6, 2)} {digits.Substring(8, 2)}";
            }

           
            return phone;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); 
        }
    }
}