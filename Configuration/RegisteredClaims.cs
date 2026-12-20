using System.Security.Claims;

namespace Authorization.Configuration
{
    public class RegisteredClaims
    {
        public enum Keys
        {
            Office_Administration,
            Customers_Administrator,
            Suppliers_Administrator,
        }
        public static Claim KeyToClaim(Keys key)
        {
            {
                return key switch
                {
                    Keys.Office_Administration =>
                        new Claim("Office Administration", ""),
                    
                    Keys.DirettoreAmministrativo =>
                        new Claim("Administrator", "Customers"),

                    Keys.ResponsabileDegliAcquisti =>
                        new Claim("Administrator", "Suppliers"),

                    _ => throw new ArgumentOutOfRangeException(nameof(key))
                };
            }
        }
    }
}
