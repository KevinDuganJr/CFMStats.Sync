using System;
using System.Globalization;
using System.Text;

namespace CFMStats.Sync.Helpers
{
    public static class Helper
    {
        public static bool BooleanNull(object dbvalue)
        {
            if(ReferenceEquals(dbvalue, DBNull.Value))
            {
                return false;
            }

            if(dbvalue == null)
            {
                return false;
            }

            return Convert.ToBoolean(dbvalue);
        }

      

        public static DateTime DatetimeNull(object dbvalue)
        {
            if(ReferenceEquals(dbvalue, DBNull.Value))
            {
                return DateTime.MinValue;
            }

            if(dbvalue == null)
            {
                return DateTime.MinValue;
            }

            return Convert.ToDateTime(dbvalue);
        }

        public static decimal DecimalNull(object dbvalue)
        {
            if(ReferenceEquals(dbvalue, DBNull.Value))
            {
                return 0;
            }

            if(dbvalue == null)
            {
                return 0;
            }

            return Convert.ToDecimal(dbvalue);
        }

        public static double DoubleNull(object dbvalue)
        {
            if(ReferenceEquals(dbvalue, DBNull.Value))
            {
                return 0.0;
            }

            return dbvalue == null ? 0.0 : Convert.ToDouble(dbvalue);
        }

        public static string GetAverage(int Total, int Value)
        {
            var sValue = string.Empty;

            if(Total == 0)
            {
                sValue = "0";
            }
            else
            {
                var average = Total / (double) Value;
                sValue = $"{average:0.##}";
            }

            return sValue;
        }

        /// <summary>
        ///     Return the percentage
        /// </summary>
  
        public static int IntegerNull(object dbvalue)
        {
            if(ReferenceEquals(dbvalue, DBNull.Value))
            {
                return 0;
            }

            if(dbvalue == null)
            {
                return 0;
            }

            return Convert.ToInt32(dbvalue);
        }




        /// <summary>
        ///     Convert Hexidecimal to Integer
        /// </summary>
        public static int ReturnInteger(string hexValue)
        {
            var intAgain = int.Parse(hexValue, NumberStyles.HexNumber);
            return intAgain;
        }

        public static string StringNull(object dbvalue)
        {
            if(ReferenceEquals(dbvalue, DBNull.Value))
            {
                return "";
            }

            if(dbvalue == null)
            {
                return "";
            }

            return dbvalue.ToString();
        }

        public static string TimeElapsed(DateTime startTime)
        {
            var span = DateTime.UtcNow.Subtract(startTime);

            var sb = new StringBuilder();

            if(span.Minutes >= 0)
            {
                sb.Append($"{span.Minutes} minutes,");
            }

            if(span.Seconds >= 0)
            {
                sb.Append($" {span.Seconds} seconds,");
            }

            return $"{sb} {span.Milliseconds} milliseconds.";
        }

        /// <summary>
        ///     Make sure value is not less than 0 and not greater than 2.375 QB Rating
        /// </summary>
        private static double SetMinMax(double value)
        {
            var dValue = value;

            if(value > 2.375)
            {
                dValue = 2.375;
            }
            else if(value < 0)
            {
                dValue = 0.0;
            }

            return dValue;
        }
    }

    public static class DateTimeExtensions
    {
        public static DateTime StartOfWeek(this DateTime dt, DayOfWeek startOfWeek)
        {
            var diff = dt.DayOfWeek - startOfWeek;
            if(diff < 0)
            {
                diff += 7;
            }

            return dt.AddDays(-1 * diff).Date;
        }
    }
}