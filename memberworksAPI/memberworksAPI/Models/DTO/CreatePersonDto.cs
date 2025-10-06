namespace memberworksAPI.Models;

public class CreatePersonDto
{
    public string firstName { get; set; } = string.Empty;
    public string lastName { get; set; } = string.Empty;
    public string email { get; set; } = string.Empty;
    public List<int> roleIds { get; set; } = new();
}