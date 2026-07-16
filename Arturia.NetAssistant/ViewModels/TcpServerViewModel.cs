using Arturia.NetAssistant.Events;
using Arturia.NetAssistant.Models;
using Arturia.NetAssistant.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

namespace Arturia.NetAssistant.ViewModels;

public sealed class TcpServerViewModel : BindableBase
{
    private readonly TcpServerService _tcpServerService;
    private readonly IEventAggregator _eventAggregator;
    private CancellationTokenSource? _serverCancellation;
    private string _port = "9000";
    private string _message = string.Empty;
    private string _status = "未监听";
    private bool _isListening;
    private bool _isClientConnected;
    private string _clientEndpoint = "等待客户端";

    public TcpServerViewModel(TcpServerService tcpServerService, IEventAggregator eventAggregator)
    {
        _tcpServerService = tcpServerService;
        _eventAggregator = eventAggregator;
        StartCommand = new DelegateCommand(Start, CanStart);
        StopCommand = new DelegateCommand(Stop, () => IsListening);
        SendCommand = new DelegateCommand(Send, CanSend);
    }

    public string Port
    {
        get => _port;
        set
        {
            if (SetProperty(ref _port, value))
            {
                StartCommand.RaiseCanExecuteChanged();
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

    public bool IsListening
    {
        get => _isListening;
        private set
        {
            if (SetProperty(ref _isListening, value))
            {
                StartCommand.RaiseCanExecuteChanged();
                StopCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsClientConnected
    {
        get => _isClientConnected;
        private set
        {
            if (SetProperty(ref _isClientConnected, value))
            {
                SendCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand StartCommand { get; }

    public DelegateCommand StopCommand { get; }

    public DelegateCommand SendCommand { get; }

    private bool CanStart()
    {
        return !IsListening && TryGetPort(out _);
    }

    private bool CanSend()
    {
        return IsClientConnected && !string.IsNullOrWhiteSpace(Message);
    }

    private async void Start()
    {
        if (!TryGetPort(out int port))
        {
            Status = "端口必须在 1 到 65535 之间。";
            return;
        }

        try
        {
            _tcpServerService.Start(port);
            IsListening = true;
            Status = $"正在监听 0.0.0.0:{port}";
            PublishLog("系统", Status);
            _serverCancellation = new CancellationTokenSource();
            await AcceptClientAsync(_serverCancellation.Token);
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception exception)
        {
            Status = $"监听失败：{exception.Message}";
            PublishLog("系统", Status);
            StopServer();
        }
    }

    private async Task AcceptClientAsync(CancellationToken cancellationToken)
    {
        _clientEndpoint = await _tcpServerService.AcceptClientAsync(cancellationToken);
        IsClientConnected = true;
        Status = $"客户端已连接：{_clientEndpoint}";
        PublishLog("系统", Status);
        await ReceiveLoopAsync(cancellationToken);
    }

    private void Stop()
    {
        _serverCancellation?.Cancel();
        StopServer();
        Status = "已停止监听";
        PublishLog("系统", Status);
    }

    private async void Send()
    {
        try
        {
            string content = Message;
            await _tcpServerService.SendAsync(content, CancellationToken.None);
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
                string? content = await _tcpServerService.ReadLineAsync(cancellationToken);
                if (content is null)
                {
                    Status = "客户端已断开";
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
                StopServer();
            }
        }
    }

    private void StopServer()
    {
        _tcpServerService.Stop();
        IsClientConnected = false;
        IsListening = false;
        _clientEndpoint = "等待客户端";
    }

    private bool TryGetPort(out int port)
    {
        return int.TryParse(Port, out port) && port is > 0 and <= 65535;
    }

    private void PublishLog(string direction, string content)
    {
        _eventAggregator.GetEvent<LogEntryEvent>().Publish(
            new LogEntry(DateTime.Now, "TCP", direction, _clientEndpoint, content));
    }
}
