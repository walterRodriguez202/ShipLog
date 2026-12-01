namespace ShipLog.Api.Models;

public class Application {
    public int Id { get; set; }
    public string Name { get; set; } = ""; 

    public string? RepoUrl { get; set; }       // optional: can be null

}