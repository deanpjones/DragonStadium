using Dragon.API.Helper;
using Dragon.API.Model;
using System.Net.Http.Json;
using System.Net.Http.Headers;
using Dragon.Database.Model;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.WriteLine("Hello, Dragon Console!");

        DragonClient dragonClient = new DragonClient("http://localhost:5163");
        string ping = await dragonClient.Ping();

        LoginRequest loginRequest = new LoginRequest()
        {
            Email = "john.doe@example.com",
            Password = "P@ssw0rd"
        };

        bool register = await dragonClient.Register(loginRequest);
        bool login = await dragonClient.Login(loginRequest);

        string pingSecured = await dragonClient.PingSecured();

        IEnumerable<Ticket> tickets = await dragonClient.GetAllTickets();
        Ticket? ticket1 = await dragonClient.GetTicketById(100);
        Ticket? ticket2 = await dragonClient.GetTicketByName("Joel");

        TicketRequest ticket3 = new TicketRequest()
        {
            Name = "George",
            Type = "MonthlyPass",
            Expiry = new DateTime(2026, 01, 31)                                     // old date
        };
        int ticket3Id = await dragonClient.CreateTicket(ticket3);
        int ticket3Id_duplicate = await dragonClient.CreateTicket(ticket3);         // create a duplicate (delete later)
        ticket3.Expiry = new DateTime(2027, 01, 31);
        int ticket3Updated = await dragonClient.UpdateTicket(ticket3Id, ticket3);
        var ticket3DupDeleted = await dragonClient.DeleteTicket(ticket3Id_duplicate);

       
        Console.Read();
    }
}