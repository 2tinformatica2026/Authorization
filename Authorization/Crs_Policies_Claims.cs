using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace [Application Name].Authorization
{
    [Table("Crs_Policies_Claims")]
    [PrimaryKey(nameof(PolicyId),nameof(ClaimId))]
    public class Crs_Policies_Claims
    {
       [Column("PolicyId")]
       public int PolicyId { get; set; }
       [Column("ClaimId")]
       public int ClaimId { get; set; }
    }
}
