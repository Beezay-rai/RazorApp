namespace Frontend.Models;

public class UserModel
{
    public string firstName { get; set; }
    public string lastName { get; set; }
    public string username { get; set; }
    public string email { get; set; }
    public bool active { get; set; }
    public string phoneNumber { get; set; }
    public bool emailConfirmed { get; set; }
}