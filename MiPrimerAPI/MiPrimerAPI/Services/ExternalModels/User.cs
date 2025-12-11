namespace MiPrimerAPI.Services.ExternalModels
{
    public class User
    {
        public int Id { get; set; }
        public string Email { get; set; } = default!;
        public string First_Name { get; set; } = default!;
        public string Last_Name { get; set; } = default!;
        public string Avatar { get; set; } = default!;
    }
}

