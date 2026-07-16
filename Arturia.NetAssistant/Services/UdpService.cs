using System.Net.Sockets;
using System.Text;

namespace Arturia.NetAssistant.Services;

public sealed class UdpService
{
    private UdpClient? _receiver;

    public async Task SendAsync(string host, int port, string message, CancellationToken cancellationToken)
    {
        using var sender = new UdpClient();
        byte[] bytes = Encoding.UTF8.GetBytes(message);
        await sender.SendAsync(bytes, host, port, cancellationToken);
    }

    public void StartReceive(int port)
    {
        StopReceive();
        _receiver = new UdpClient(port);
    }

    public async Task<UdpReceiveResult> ReceiveAsync(CancellationToken cancellationToken)
    {
        if (_receiver is null)
        {
            throw new InvalidOperationException("UDP 尚未开始监听。");
        }

        return await _receiver.ReceiveAsync(cancellationToken);
    }

    public void StopReceive()
    {
        _receiver?.Dispose();
        _receiver = null;
    }
}
