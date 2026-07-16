using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Arturia.NetAssistant.Services;

public sealed class TcpServerService
{
    private TcpListener? _listener;
    private TcpClient? _client;
    private StreamReader? _reader;
    private StreamWriter? _writer;

    public void Start(int port)
    {
        Stop();
        _listener = new TcpListener(IPAddress.Any, port);
        _listener.Start();
    }

    public async Task<string> AcceptClientAsync(CancellationToken cancellationToken)
    {
        if (_listener is null)
        {
            throw new InvalidOperationException("TCP 服务端尚未开始监听。");
        }

        _client = await _listener.AcceptTcpClientAsync(cancellationToken);
        NetworkStream stream = _client.GetStream();
        _reader = new StreamReader(stream, new UTF8Encoding(false), false, 4096, true);
        _writer = new StreamWriter(stream, new UTF8Encoding(false), 4096, true) { AutoFlush = true };
        return _client.Client.RemoteEndPoint?.ToString() ?? "未知端点";
    }

    public async Task SendAsync(string message, CancellationToken cancellationToken)
    {
        if (_writer is null)
        {
            throw new InvalidOperationException("当前没有已连接的客户端。");
        }

        await _writer.WriteLineAsync(message.AsMemory(), cancellationToken);
    }

    public async Task<string?> ReadLineAsync(CancellationToken cancellationToken)
    {
        if (_reader is null)
        {
            throw new InvalidOperationException("当前没有已连接的客户端。");
        }

        return await _reader.ReadLineAsync(cancellationToken);
    }

    public void Stop()
    {
        _writer?.Dispose();
        _reader?.Dispose();
        _client?.Dispose();
        _listener?.Stop();
        _writer = null;
        _reader = null;
        _client = null;
        _listener = null;
    }
}
