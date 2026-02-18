namespace DashboardApp.Models
{
    public class Elements
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        public ICollection<ElementCoordinate> Coordinates { get; set; } = new List<ElementCoordinate>();
    }
}
