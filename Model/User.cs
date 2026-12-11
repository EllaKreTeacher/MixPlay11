namespace Model;

// A user of the site. Passes between the layers as JSON, so it uses public properties
// (JSON only sees public properties — a class with private fields and Get/Set arrives as {}).
public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = "";

    // The full name, for example "Noa Levi"
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";

    // Sent only from the page to the API (register / login). The API never sends it back.
    public string Password { get; set; } = "";

    // "Admin" or "Student" (from the Roles table)
    public string RoleName { get; set; } = "";
    public DateTime JoinDate { get; set; }

    // The profile picture (BLOB) and its type, for example "image/png". Null = no picture.
    // Only register and the profile page send it: lists of users do not carry the pictures.
    public byte[]? ProfileImage { get; set; }
    public string ProfileImageType { get; set; } = "";

    public User() { }
}
