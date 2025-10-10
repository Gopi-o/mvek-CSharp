namespace TelBookAPI.Models;

public class CreateContactRequest
{
    public string PhoneNumber { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Type { get; set; } = "personal";
    public string? Company { get; set; }
}