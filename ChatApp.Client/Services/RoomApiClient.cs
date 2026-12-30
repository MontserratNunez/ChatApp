using System.Net.Http.Json;
using ChatApp.Client.Contracts.Rooms;

namespace ChatApp.Client.Services;

public class RoomApiClient(HttpClient http)
{
    public async Task<List<RoomDto>> GetRoomsAsync() =>
        await http.GetFromJsonAsync<List<RoomDto>>("api/rooms") ?? [];

    public async Task CreateRoomAsync(CreateRoomRequest request)
    {
        using var response = await http.PostAsJsonAsync("api/rooms", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task JoinRoomAsync(Guid roomId)
    {
        using var response = await http.PostAsync($"api/rooms/{roomId}/join", content: null);
        response.EnsureSuccessStatusCode();
    }
}
