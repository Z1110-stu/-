using System;

namespace ChangchunMetroGIS.Models
{
    public class MetroLine
    {
        public int LineId { get; set; }
        public string LineCode { get; set; }
        public string LineName { get; set; }
        public string LineColor { get; set; }
        public string SystemType { get; set; }
        public string OperationStatus { get; set; }
        public DateTime? OpenDate { get; set; }
        public decimal? MileageKm { get; set; }
        public string Remark { get; set; }

        public override string ToString()
        {
            return LineName;
        }
    }
}
