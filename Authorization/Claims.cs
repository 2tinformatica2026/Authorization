using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace [Application Name].UserAuthorization
{
    [Table("Claims")]
    [PrimaryKey(nameof(ClaimId))]
    [Index(nameof(ClaimType),nameof(ClaimValue),IsUnique =true)]
    public class Claims
    {
        [Column("ClaimId")]
        public int ClaimId {  get; set; }
        [Column("ClaimType")]
        public string ClaimType { get; set; } = string.Empty;
        [Column("ClaimValue")]
        public string? ClaimValue { get; set; } 
    }
}
