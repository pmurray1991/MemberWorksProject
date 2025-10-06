namespace memberworksAPI.Models;

public class Role
{
    public int Id { get; set; }
    public string role { get; set; }
    
    public ICollection<PersonRole> PersonRoles { get; set; } = [];
}