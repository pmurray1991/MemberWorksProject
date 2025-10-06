namespace memberworksAPI.Models;

public class Person
{
    public int Id { get; set; }
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string email { get; set; }
    public DateTime createdAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<PersonRole> PersonRoles { get; set; } = [];
    public ICollection<PersonProgram> PersonPrograms { get; set; } = [];
}