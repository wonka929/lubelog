using System;
using System.Collections.Generic;

namespace CarCareTracker.Models
{
    public class FuelTempRecord
    {
        public string Date { get; set; }
        public DateTime DateParsed { get; set; }
        public double? MPG { get; set; }
        public double? Temp { get; set; }
    }

    public class FuelTempRecordsModel
    {
        public List<FuelTempRecord> Records { get; set; } = new List<FuelTempRecord>();
        public string MPGUnit { get; set; }
        public string TempUnit { get; set; }
    }
}
