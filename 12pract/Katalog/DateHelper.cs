using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace _12pract.Katalog
{
    public static class DateHelper
    {
        public static int CalculateAge(string birthDateStr)
        {
            if (string.IsNullOrEmpty(birthDateStr))
                return 0;

            if (DateTime.TryParseExact(birthDateStr, "dd.MM.yyyy",
                null, DateTimeStyles.None, out DateTime birthDate))
            {
                var today = DateTime.Today;
                var age = today.Year - birthDate.Year;

                if (birthDate.Date > today.AddYears(-age))
                    age--;

                return age;
            }

            return 0;
        }

    
        public static bool IsAdult(string birthDateStr)
        {
            var age = CalculateAge(birthDateStr);
            return age >= 18;
        }

       
        public static string GetAgeString(string birthDateStr)
        {
            var age = CalculateAge(birthDateStr);
            if (age == 0)
                return "Дата рождения не указана";

            var isAdult = IsAdult(birthDateStr);
            string adultStatus = isAdult ? "совершеннолетний" : "несовершеннолетний";
            return $"{age} лет ({adultStatus})";
        }

     
        public static string FormatDate(string dateStr, string format = "dd.MM.yyyy")
        {
            if (DateTime.TryParseExact(dateStr, "dd.MM.yyyy",
                null, DateTimeStyles.None, out DateTime date))
            {
                return date.ToString(format);
            }
            return dateStr;
        }
        public static string GetDaysSinceLastAppointment(List<Appoint> appointments)
        {
            if (appointments == null || appointments.Count == 0)
                return "Первый прием в клинике";

          
            var lastAppointment = appointments.Last();
            if (DateTime.TryParseExact(lastAppointment.Date, "dd.MM.yyyy",
                null, DateTimeStyles.None, out DateTime lastDate))
            {
                var today = DateTime.Today;
                var daysDifference = (today - lastDate).Days;

                if (daysDifference == 0)
                    return "Последний прием был сегодня";
                else if (daysDifference == 1)
                    return "Последний прием был вчера";
                else
                    return $"С последнего приема прошло {daysDifference} дней";
            }

            return "Дата последнего приема некорректна";
        }

        
        public static DateTime? GetLastAppointmentDate(List<Appoint> appointments)
        {
            if (appointments == null || appointments.Count == 0)
                return null;

            var lastAppointment = appointments.Last();
            if (DateTime.TryParseExact(lastAppointment.Date, "dd.MM.yyyy",
                null, DateTimeStyles.None, out DateTime lastDate))
            {
                return lastDate;
            }

            return null;
        }

    }
}


