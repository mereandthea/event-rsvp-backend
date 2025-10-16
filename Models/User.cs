using System.Collections.Generic;

namespace EventRsvpApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        // relasi ke RSVP (bisa kosong saat pertama dibuat)
        public List<RSVP>? RSVPs { get; set; }
    }
}
