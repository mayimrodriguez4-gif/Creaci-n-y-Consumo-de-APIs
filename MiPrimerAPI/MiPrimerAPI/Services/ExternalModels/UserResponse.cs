using System.Collections.Generic;

namespace MiPrimerAPI.Services.ExternalModels
{
    public class UserResponse
    {
        public int Page { get; set; }
        public int Per_Page { get; set; }
        public List<User> Data { get; set; } = new List<User>();
    }
}
