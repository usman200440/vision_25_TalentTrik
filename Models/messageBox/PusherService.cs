using PusherServer;
using System.Threading.Tasks;
namespace Vision_2025__GigHire_.Models.messageBox;
public class PusherService
{
    private readonly Pusher _pusher;

    public PusherService()
    {
        var options = new PusherOptions { Cluster = "ap2", Encrypted = true };
        _pusher = new Pusher(
            "2028824",
            "d15d30baec4ea46ee706",
            "a8aa935afa364e7b5b90",
            options);
    }

    public async Task SendMessage(int receiverId, int senderId, string message)
    {
        var channel = $"private-user-{receiverId}";
        await _pusher.TriggerAsync(channel, "new-message", new
        {
            sender_id = senderId,
            message = message
        });
    }
}
