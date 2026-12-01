namespace ShipLog.Api.Models;

public class Deployment
{

    public int Id { get; set; }
    public int ApplicationId { get; set; }
    public Application? Application { get; set; }
    public int DeployTargetId { get; set; }
    public DeployTarget? DeployTarget { get; set; }
    public string Version { get; set; } = ""; 
    public string CommitSha { get; set; } = ""; 
    public string Status { get; set; } = "";
    public DateTime DeployedAt { get; set; }
    public string? DeployedBy { get; set; } 
    
}