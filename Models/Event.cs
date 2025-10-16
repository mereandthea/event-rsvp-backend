using System;
using System.Collections.Generic;

namespace EventRsvpApi.Models
{
    public class Event
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Location { get; set; } = string.Empty;

        // relasi ke RSVP
        public List<RSVP>? RSVPs { get; set; }
    }
}
