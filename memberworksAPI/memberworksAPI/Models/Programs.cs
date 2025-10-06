namespace memberworksAPI.Models;

public class Programs
{
    public int Id { get; set; }
    public string name { get; set; }
    public string? description { get; set; }
    public DateTime startDate { get; set; }
    public DateTime endDate { get; set; }
    
    public ICollection<PersonProgram> PersonPrograms { get; set; } = [];
}