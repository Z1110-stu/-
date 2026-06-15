namespace ChangchunMetroGIS.Models
{
    public class MetroStation
    {
        public int StationId { get; set; }
        public int LineId { get; set; }
        public string LineCode { get; set; }
        public string LineName { get; set; }
        public string LineColor { get; set; }
        public int SequenceNo { get; set; }
        public string StationName { get; set; }
        public decimal Longitude { get; set; }
        public decimal Latitude { get; set; }
        public int NodeTypeId { get; set; }
        public string NodeType { get; set; }
        public string District { get; set; }
        public bool IsTransfer { get; set; }
        public string Remark { get; set; }
    }
}
