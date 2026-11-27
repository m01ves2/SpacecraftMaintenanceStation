namespace SpacecraftMaintenanceStation.BlazorWasm.Models
{
    public class AddMaintenanceRequestModel
    {
        public int BayId { get; set; }
        public string? SpaceCraftRegistrationNumber {  get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
        public string WorkDescription { get; set; } = string.Empty;
    }
}
