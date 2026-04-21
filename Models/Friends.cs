using System.ComponentModel.DataAnnotations;
namespace Real_Time_Chat_App.Models;
public class Friends
{

    [Key]
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public Users User { get; set; } = null!;

    public Guid FriendUserId { get; set; }
    public Users Friend { get; set; } = null!;

    public string Status { get; set; } = "Pending";
}