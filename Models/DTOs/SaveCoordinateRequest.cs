namespace DashboardApp.Models.DTOs
{
    public class SaveCoordinateRequest
    {
        public int ElementId { get; set; }
        public string? Name { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
    }
}
