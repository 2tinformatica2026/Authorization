using System.Security.Claims;

namespace Authorization.Configuration
{
    public class RegisteredClaims
    {
        public enum Keys
        {
            AmministratoreDelSistema,
            DirettoreAmministrativo,
            ResponsabileDegliAcquisti,
            Commerciale,
            DirettoreCommerciale,
            SupervisoreCommesse,
        }
        public static Claim KeyToClaim(Keys key)
        {
            {
                return key switch
                {
                    Keys.AmministratoreDelSistema =>
                        new Claim("AmministratoreDelSistema", "1"),
                    
                    Keys.DirettoreAmministrativo =>
                        new Claim("DirettoreAmministrativo", "2"),

                    Keys.ResponsabileDegliAcquisti =>
                        new Claim("ResponsabileDegliAcquisti", "3"),

                    Keys.Commerciale =>
                        new Claim("Commerciale", "4"),

                    Keys.DirettoreCommerciale =>
                        new Claim("DirettoreCommerciale", "5"),

                    Keys.SupervisoreCommesse =>
                        new Claim("SupervisoreCommesse", "6"),

                    _ => throw new ArgumentOutOfRangeException(nameof(key))
                };
            }
        }
    }
}
