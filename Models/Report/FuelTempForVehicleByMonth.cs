using System.Collections.Generic;

namespace CarCareTracker.Models
{
    public class FuelTempForVehicleByMonth
    {
        public List<CostForVehicleByMonth> MPGData { get; set; } = new List<CostForVehicleByMonth>();
        public List<CostForVehicleByMonth> TempData { get; set; } = new List<CostForVehicleByMonth>();
        public string MPGUnit { get; set; }
        public string TempUnit { get; set; }
    }
}
