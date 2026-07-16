using System.IO;
using System.Net.Sockets;
using System.Text;

namespace Arturia.NetAssistant.Services;

public sealed class TcpClientService
{
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    public bool IsConnected => _client?.Connected == true;

    public async Task ConnectAsync(string host, int port, CancellationToken cancellationToken)
    {
        await DisconnectAsync();

        var client = new TcpClient();
        await client.ConnectAsync(host, port, cancellationToken);

        NetworkStream stream = client.GetStream();
        _client = client;
        _reader = new StreamReader(stream, new UTF8Encoding(false), false, 4096, true);
        _writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, true) { AutoFlush = true };
    }

    public async Task SendAsync(string message, CancellationToken cancellationToken)
    {
        if (_writer is null)
        {
            throw new InvalidOperationException("TCP 客户端尚未连接。");
        }

        await _writer.WriteLineAsync(message.AsMemory(), cancellationToken);
    }

    public async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        if (_reader is null)
        {
            throw new InvalidOperationException("TCP 客户端尚未连接。");
        }

        return await _reader.ReadLineAsync(cancellationToken);
    }

    public Task DisconnectAsync()
    {
        _writer?.Dispose();
        _reader?.Dispose();
        _client?.Dispose();
        _writer = null;
        _reader = null;
        _client = null;
        return Task.CompletedTask;
    }
}
