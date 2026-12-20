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
                        new Claim("Office Administration", "1"),
                    
                    Keys.DirettoreAmministrativo =>
                        new Claim("Customers Administrator", "2"),

                    Keys.ResponsabileDegliAcquisti =>
                        new Claim("Suppliers Administrator", "3"),

                    _ => throw new ArgumentOutOfRangeException(nameof(key))
                };
            }
        }
    }
}
