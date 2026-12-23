namespace WebBanHang.Models;

public class UserListItemViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public IList<string> Roles { get; set; } = [];
    public bool IsLocked { get; set; }
}
