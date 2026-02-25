using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Entities;

public class User
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public int Age { get; set; }
}