using System;

namespace Sana04
{
    public class MyDate
    {
        protected int year;
        protected int month;
        protected int day;
        protected int hours;
        protected int minutes;

        public int Year { get { return year; } set { year = value; } }
        public int Month { get { return month; } set { month = value; } }
        public int Day { get { return day; } set { day = value; } }
        public int Hours { get { return hours; } set { hours = value; } }
        public int Minutes { get { return minutes; } set { minutes = value; } }

        public MyDate()
        {
            year = 2024; month = 1; day = 1; hours = 0; minutes = 0;
        }

        public MyDate(int year, int month, int day, int hours, int minutes)
        {
            this.year = year; this.month = month; this.day = day; this.hours = hours; this.minutes = minutes;
        }

        public MyDate(int year, int month, int day)
        {
            this.year = year; this.month = month; this.day = day; hours = 0; minutes = 0;
        }

        public MyDate(MyDate other)
        {
            year = other.year; month = other.month; day = other.day; hours = other.hours; minutes = other.minutes;
        }
    }
}