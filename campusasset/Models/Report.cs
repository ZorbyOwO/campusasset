namespace campusasset.Models
{
    public class Report
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string AssetName { get; set; } = string.Empty;
        public string AssetType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string RoomBuilding { get; set; } = string.Empty;
        public string GpsLocation { get; set; } = string.Empty;
        public DateTime ReportedDate { get; set; } = DateTime.Now;
        public ReportStatus Status { get; set; } = ReportStatus.Pending;
        public string ImagePath { get; set; } = string.Empty;
        public string VideoPath { get; set; } = string.Empty;
        public string ReportedBy { get; set; } = string.Empty;
        public string ReportedByName { get; set; } = string.Empty;
    }

    public enum ReportStatus
    {
        Pending,
        InProgress,
        Completed
    }
}
