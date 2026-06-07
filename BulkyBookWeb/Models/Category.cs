using System.ComponentModel.DataAnnotations;

namespace BulkyBookWeb.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; } //If name of column is Id no need to specify [Key] data annotation explicitly EF Core automatiocally does it
        public string Name { get; set; } = string.Empty;
    }
}
