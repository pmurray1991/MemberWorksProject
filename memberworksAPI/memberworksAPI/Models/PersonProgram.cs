namespace memberworksAPI.Models;

public class PersonProgram
{
    public int PersonId { get; set; }
    public Person Person { get; set; }
    
    public int ProgramId { get; set; }
    public Programs Program { get; set; }
    
    public DateTime createdAt { get; set; } = DateTime.Now;
}