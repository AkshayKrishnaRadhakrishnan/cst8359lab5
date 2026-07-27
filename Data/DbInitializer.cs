using Lab5_EventManagerAPI.Models;

namespace Lab5_EventManagerAPI.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Events.Any())
                return;

            var events = new List<Event>
            {
                new Event
                {
                    Title = "Routing Workshop",
                    Description = "A hands-on workshop covering ASP.NET Core routing.",
                    Date = new DateTime(2026, 3, 17),
                    Location = "Algonquin College - T Building",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Alice Smith", Email = "alice@example.com" },
                        new Attendee { Name = "Bob Jones", Email = "bob@example.com" }
                    }
                },
                new Event
                {
                    Title = "Tech Conference 2026",
                    Description = "A full-day conference about cloud, AI, and enterprise apps.",
                    Date = new DateTime(2026, 3, 27),
                    Location = "Ottawa Convention Centre",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Carol White", Email = "carol@example.com" },
                        new Attendee { Name = "David Brown", Email = "david@example.com" }
                    }
                },
                new Event
                {
                    Title = "EF Core Bootcamp",
                    Description = "Deep dive into Entity Framework Core with hands-on labs.",
                    Date = new DateTime(2026, 4, 6),
                    Location = "Online",
                    Attendees = new List<Attendee>
                    {
                        new Attendee { Name = "Eve Davis", Email = "eve@example.com" },
                        new Attendee { Name = "Frank Miller", Email = "frank@example.com" }
                    }
                }
            };

            context.Events.AddRange(events);
            context.SaveChanges();
        }
    }
}