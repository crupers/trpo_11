using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace _12pract
{
    public class age: IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string birthdayStr)
            {
                try
                {
                    if (DateTime.TryParseExact(birthdayStr, "dd.MM.yyyy",
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birthDate))
                    {
                        int age = CalculateAge(birthDate);


                   
                        return age >= 18 ? "Совершеннолетний" : "Несовершеннолетний";
                    }
                }
                catch
                {
                
                }
            }

          

            return "Возраст неизвестен";
        }

        private int CalculateAge(DateTime birthDate)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - birthDate.Year;

          
            if (birthDate.Date > today.AddYears(-age))
            {
                age--;
            }

            return age;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
