using System;

namespace Sana04
{
    public class Airplane
    {
        protected string startCity;
        protected string finishCity;
        protected MyDate startDate;
        protected MyDate finishDate;

        public string StartCity { get { return startCity; } set { startCity = value; } }
        public string FinishCity { get { return finishCity; } set { finishCity = value; } }
        public MyDate StartDate { get { return startDate; } set { startDate = value; } }
        public MyDate FinishDate { get { return finishDate; } set { finishDate = value; } }

        public Airplane()
        {
            startCity = "Kyiv"; finishCity = "Lviv";
            startDate = new MyDate(); finishDate = new MyDate();
        }

        public Airplane(string startCity, string finishCity, MyDate startDate, MyDate finishDate)
        {
            this.startCity = startCity; this.finishCity = finishCity;
            this.startDate = startDate; this.finishDate = finishDate;
        }

        public Airplane(string startCity, string finishCity)
        {
            this.startCity = startCity; this.finishCity = finishCity;
            startDate = new MyDate(); finishDate = new MyDate();
        }

        public Airplane(Airplane other)
        {
            startCity = other.startCity; finishCity = other.finishCity;
            startDate = new MyDate(other.startDate); finishDate = new MyDate(other.finishDate);
        }

        public int GetTotalTime()
        {
            DateTime start = new DateTime(startDate.Year, startDate.Month, startDate.Day, startDate.Hours, startDate.Minutes, 0);
            DateTime finish = new DateTime(finishDate.Year, finishDate.Month, finishDate.Day, finishDate.Hours, finishDate.Minutes, 0);
            TimeSpan diff = finish - start;
            return (int)diff.TotalMinutes;
        }

        public bool IsArrivingToday()
        {
            return startDate.Year == finishDate.Year &&
                   startDate.Month == finishDate.Month &&
                   startDate.Day == finishDate.Day;
        }
    }
}