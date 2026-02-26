class Booking
{
    public string EventName { get; set; }
    public string CustomerName { get; set; }
}

static void Main()
{
    var bookings = new List<Booking>
    {
        new Booking { EventName = "Music Concert", CustomerName = "Rahul" },
        new Booking { EventName = "Music Concert", CustomerName = "Priya" },
        new Booking { EventName = "Tech Conference", CustomerName = "Aman" }
    };

    var groupByEvent = from b in bookings
                       group b by b.EventName into g
                       select new { Event = g.Key, Count = g.Count() };

    foreach (var e in groupByEvent)
    {
        Console.WriteLine($"{e.Event} - Total Bookings: {e.Count}");
    }
}
Music Concert -Total Bookings: 2
Tech Conference -Total Bookings: 1
