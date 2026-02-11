using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace [Application Name].UserAuthorization
{
    [Table(name: "Policies")]
    [PrimaryKey(nameof(PolicyId))]
    [Index(nameof(PolicyName),IsUnique =true)]
    public class Policies
    {
        [Column("PolicyId")]
        public int PolicyId {  get; set; } 
        [Required]
        [Column("PolicyName")]
        public string PolicyName { get; set; } = string.Empty;
    }
}
