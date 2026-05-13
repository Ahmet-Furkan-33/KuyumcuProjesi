using System.ComponentModel.DataAnnotations;

namespace KuyumcuApp.Models;
public class Admin
{
    [Key]
    public int AdminId { get; set; }
    public string? AdminUserName { get; set; }
    public string? AdminPassword { get; set; }
    public string? AdminRole { get; set; }
}