using System.Collections.Generic;

namespace CarCareTracker.Models
{
    public class FuelTempPoint
    {
        public double X { get; set; }
        public double Y { get; set; }
        public string Label { get; set; }
    }

    public class FuelTempScatterModel
    {
        public List<FuelTempPoint> Points { get; set; } = new List<FuelTempPoint>();
        public string MPGUnit { get; set; }
        public string TempUnit { get; set; }
    }
}
