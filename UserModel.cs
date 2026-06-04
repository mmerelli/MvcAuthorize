using System;

namespace MvcAuthorize
{
    public class UserModel
    {
        public string CodiceFiscale { get; set; } = string.Empty;
        public string Nome { get; set; } = string.Empty;
        public string Cognome { get; set; } = string.Empty;
        public DateTime DataNascita { get; set; }
        public DateTime Timestamp { get; set; }
    }
}