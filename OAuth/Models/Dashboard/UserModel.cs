namespace OAuth.Models.Dashboard
{
    public class UserModel
    {
        public string? Name { get; set; }               // Full name
        public string? GivenName { get; set; }          // First name
        public string? FamilyName { get; set; }         // Last name
        public string? Email { get; set; }              // Email address
        public string? ProfilePicture { get; set; }     // Profile image URL
        public string? Locale { get; set; }             // e.g., "en"
        public string? Subject { get; set; }            // Unique Google ID (sub claim)
        public string? HostedDomain { get; set; }       // Google Workspace domain (if any)
        public string? EmailVerified { get; set; }      // "true"/"false"
    }
}
