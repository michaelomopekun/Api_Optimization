namespace ApiOptimization.Model;
public class ServiceRequest
{
    public string Id { get; set; }
    public string DriverId { get; set; }
    public string? ProviderId { get; set; }
    public string Status { get; set; } = "PENDING";
    public string Description { get; set; }
    public string Location { get; set; }
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public DateTime? AssignedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? ServiceType { get; set; }
    public DateTime? PaidAt { get; set; }
}