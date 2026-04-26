using System;
using System.Globalization;

namespace ClassIsland.Helpers;

public static class ChineseLunarHelper
{
    private static readonly ChineseLunisolarCalendar ChineseCalendar = new ChineseLunisolarCalendar();

    public static DateTime GetDateOfLunarSixteenth(DateTime currentDate)
    {
        int gregorianYear = currentDate.Year;
        int gregorianMonth = currentDate.Month;

        if (gregorianMonth >= 7)
        {
            return new DateTime(gregorianYear, 9, 1);
        }

        int lunarYear = ChineseCalendar.GetYear(currentDate);

        try
        {
            DateTime lunarNewYear = ChineseCalendar.ToDateTime(lunarYear, 1, 1, 0, 0, 0, 0);
            return lunarNewYear.AddDays(15);
        }
        catch
        {
            return new DateTime(gregorianYear, 2, 15);
        }
    }

    public static DateTime CalculateSemesterStartTime(DateTime currentDate)
    {
        return GetDateOfLunarSixteenth(currentDate);
    }
}