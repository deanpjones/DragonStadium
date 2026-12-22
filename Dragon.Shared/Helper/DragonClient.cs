using Dragon.API.Model;
using Dragon.Database.Model;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Dragon.API.Helper
{
    /// <summary>
    /// A class for connecting clients.
    /// </summary>
    public class DragonClient
    {
        private readonly string _baseUri;
        private readonly HttpClient _client;

        /// <summary>
        /// Constructor.
        /// </summary>
        public DragonClient(string baseUri)
        {
            _baseUri = baseUri;
            _client = new HttpClient() { BaseAddress = new Uri(baseUri) };
        }

        /// <summary>
        /// Pings the API (unsecured) to see if it is alive.
        /// </summary>
        public async Task<string> Ping()
        {
            HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Health.Ping);
            string result = await response.Content.ReadFromJsonAsync<string>() ?? string.Empty;
            return result;
        }

        /// <summary>
        /// Pings the API (secured) to see if it is alive.
        /// </summary>
        public async Task<string> PingSecured()
        {
            HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Health.PingSecured);
            string result = await response.Content.ReadFromJsonAsync<string>() ?? string.Empty;
            return result;
        }

        /// <summary>
        /// Registers the user with email and password.
        /// </summary>
        /// <param name="loginRequest">The login request.</param>
        /// <returns>A bool if registration was successful.</returns>
        public async Task<bool> Register(LoginRequest loginRequest)
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(ApiRoutes.User.Authentication.Register, loginRequest);
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Login for the user with email and password.
        /// </summary>
        /// <param name="loginRequest">The login request.</param>
        /// <returns>True if successful.</returns>
        public async Task<bool> Login(LoginRequest loginRequest)
        {
            HttpResponseMessage respsonse = await _client.PostAsJsonAsync(ApiRoutes.User.Authentication.Login, loginRequest);
            LoginResponse? data = await respsonse.Content.ReadFromJsonAsync<LoginResponse>();

            if (data != null)
            {
                _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", data.Token);
            }

            return !string.IsNullOrEmpty(data?.Token);
        }

        /// <summary>
        /// Deletes the user.
        /// </summary>
        /// <param name="id">The user's Id.</param>
        /// <returns>True if successful.</returns>
        public async Task<bool> DeleteUser(int id)
        {
            HttpResponseMessage response = await _client.DeleteAsync($"{ApiRoutes.User.Authentication.Delete}/{id}");
            return response.IsSuccessStatusCode;
        }

        /// <summary>
        /// Gets all tickets.
        /// </summary>
        /// <returns>A list of all tickets.</returns>
        public async Task<IEnumerable<Ticket>> GetAllTickets()
        {
            HttpResponseMessage response = await _client.GetAsync(ApiRoutes.Ticket.Get.All);
            IEnumerable<Ticket>? tickets = await response.Content.ReadFromJsonAsync<IEnumerable<Ticket>>();
            return response.IsSuccessStatusCode && tickets != null ? tickets : new List<Ticket>();
        }

        /// <summary>
        /// Gets a ticket (by Id).
        /// </summary>
        /// <param name="id">The user's Id.</param>
        /// <returns>The ticket if found.</returns>
        public async Task<Ticket?> GetTicketById(int id)
        {
            HttpResponseMessage response = await _client.GetAsync($"{ApiRoutes.Ticket.Get.ById}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Ticket>();
            }

            return null;
        }

        /// <summary>
        /// Gets a ticket (by name).
        /// </summary>
        /// <param name="name">The user's Name.</param>
        /// <returns>The ticket if found.</returns>
        public async Task<Ticket?> GetTicketByName(string name)
        {
            HttpResponseMessage response = await _client.GetAsync($"{ApiRoutes.Ticket.Get.ByName}/{name}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Ticket>();
            }

            return null;
        }

        /// <summary>
        /// Creates a new ticket.
        /// </summary>
        /// <param name="request">The ticket request.</param>
        /// <returns>The new ticket Id.</returns>
        public async Task<int> CreateTicket(TicketRequest request)
        {
            HttpResponseMessage response = await _client.PostAsJsonAsync(ApiRoutes.Ticket.Create, request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<int>();
            }

            return -999;
        }

        /// <summary>
        /// Updates an existing ticket.
        /// </summary>
        /// <param name="id">The ticket Id.</param>
        /// <param name="request">The ticket request changes.</param>
        /// <returns>The ticket Id if successful.</returns>
        public async Task<int> UpdateTicket(int id, TicketRequest request)
        {
            HttpResponseMessage response = await _client.PutAsJsonAsync($"{ApiRoutes.Ticket.Update}/{id}", request);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<int>();
            }

            return -999;
        }

        /// <summary>
        /// Deletes an existing ticket.
        /// </summary>
        /// <param name="id">The ticket Id.</param>
        /// <returns>The ticket Id if successful.</returns>
        public async Task<int> DeleteTicket(int id)
        {
            HttpResponseMessage response = await _client.DeleteAsync($"{ApiRoutes.Ticket.Delete}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<int>();
            }

            return -999;
        }
    }
}
