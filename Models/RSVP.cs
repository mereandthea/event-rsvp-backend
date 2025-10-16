namespace EventRsvpApi.Models
{
    public class RSVP
    {
        public int Id { get; set; }

        // foreign key ke User
        public int UserId { get; set; }
        public User? User { get; set; }

        // foreign key ke Event
        public int EventId { get; set; }
        public Event? Event { get; set; }
    }
}
