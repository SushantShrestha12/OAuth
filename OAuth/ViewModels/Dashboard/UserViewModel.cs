namespace OAuth.ViewModels.Dashboard
{
    public class UserViewModel
    {
        public string? DisplayName { get; set; }        // Usually full name or nickname
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? AvatarUrl { get; set; }          // Profile picture URL
        public bool IsEmailVerified { get; set; }       // Convert EmailVerified to bool
        public string? Locale { get; set; }
    }

}
