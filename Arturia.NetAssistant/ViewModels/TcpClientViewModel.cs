using Arturia.NetAssistant.Events;
using Arturia.NetAssistant.Models;
using Arturia.NetAssistant.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

namespace Arturia.NetAssistant.ViewModels;

public sealed class TcpClientViewModel : BindableBase
{
    private readonly TcpClientService _tcpClientService;
    private readonly IEventAggregator _eventAggregator;
    private CancellationTokenSource? _receiveCancellation;
    private string _host = "127.0.0.1";
    private string _port = "9000";
    private string _message = string.Empty;
    private string _status = "未连接";
    private bool _isConnected;

    public TcpClientViewModel(TcpClientService tcpClientService, IEventAggregator eventAggregator)
    {
        _tcpClientService = tcpClientService;
        _eventAggregator = eventAggregator;
        ConnectCommand = new DelegateCommand(Connect, CanConnect);
        DisconnectCommand = new DelegateCommand(Disconnect, () => IsConnected);
        SendCommand = new DelegateCommand(Send, CanSend);
    }

    public string Host
    {
        get => _host;
        set
        {
            if (SetProperty(ref _host, value))
            {
                ConnectCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Port
    {
        get => _port;
        set
        {
            if (SetProperty(ref _port, value))
            {
                ConnectCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Message
    {
        get => _message;
        set
        {
            if (SetProperty(ref _message, value))
            {
                SendCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string Status
    {
        get => _status;
        private set => SetProperty(ref _status, value);
    }

    public bool IsConnected
    {
        get => _isConnected;
        private set
        {
            if (SetProperty(ref _isConnected, value))
            {
                ConnectCommand.RaiseCanExecuteChanged();
                DisconnectCommand.RaiseCanExecuteChanged();
                SendCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand ConnectCommand { get; }

    public DelegateCommand DisconnectCommand { get; }

    public DelegateCommand SendCommand { get; }

    private bool CanConnect()
    {
        return !IsConnected && !string.IsNullOrWhiteSpace(Host) && TryGetPort(out _);
    }

    private bool CanSend()
    {
        return IsConnected && !string.IsNullOrWhiteSpace(Message);
    }

    private async void Connect()
    {
        if (!TryGetPort(out int port))
        {
            Status = "端口必须在 1 到 65535 之间。";
            return;
        }

        try
        {
            Status = "正在连接...";
            await _tcpClientService.ConnectAsync(Host.Trim(), port, CancellationToken.None);
            IsConnected = true;
            Status = $"已连接到 {Host.Trim()}:{port}";
            PublishLog("系统", Status);
            _receiveCancellation = new CancellationTokenSource();
            _ = ReceiveLoopAsync(_receiveCancellation.Token);
        }
        catch (Exception exception)
        {
            Status = $"连接失败：{exception.Message}";
            PublishLog("系统", Status);
            await _tcpClientService.DisconnectAsync();
        }
    }

    private async void Disconnect()
    {
        _receiveCancellation?.Cancel();
        await _tcpClientService.DisconnectAsync();
        IsConnected = false;
        Status = "已断开连接";
        PublishLog("系统", Status);
    }

    private async void Send()
    {
        try
        {
            string content = Message;
            await _tcpClientService.SendAsync(content, CancellationToken.None);
            PublishLog("发送", content);
            Message = string.Empty;
        }
        catch (Exception exception)
        {
            Status = $"发送失败：{exception.Message}";
            PublishLog("系统", Status);
        }
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                string? content = await _tcpClientService.ReadLineAsync(cancellationToken);
                if (content is null)
                {
                    Status = "远端已断开连接";
                    PublishLog("系统", Status);
                    break;
                }

                PublishLog("接收", content);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Status = $"接收失败：{exception.Message}";
            PublishLog("系统", Status);
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                await _tcpClientService.DisconnectAsync();
                IsConnected = false;
            }
        }
    }

    private bool TryGetPort(out int port)
    {
        return int.TryParse(Port, out port) && port is > 0 and <= 65535;
    }

    private void PublishLog(string direction, string content)
    {
        _eventAggregator.GetEvent<LogEntryEvent>().Publish(
            new LogEntry(DateTime.Now, "TCP", direction, $"{Host}:{Port}", content));
    }
}
