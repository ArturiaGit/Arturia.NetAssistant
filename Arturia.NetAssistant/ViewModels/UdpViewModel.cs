using System.Text;
using Arturia.NetAssistant.Events;
using Arturia.NetAssistant.Models;
using Arturia.NetAssistant.Services;
using Prism.Commands;
using Prism.Events;
using Prism.Mvvm;

namespace Arturia.NetAssistant.ViewModels;

public sealed class UdpViewModel : BindableBase
{
    private readonly UdpService _udpService;
    private readonly IEventAggregator _eventAggregator;
    private CancellationTokenSource? _receiveCancellation;
    private string _targetHost = "127.0.0.1";
    private string _targetPort = "9001";
    private string _listenPort = "9000";
    private string _message = string.Empty;
    private string _status = "未监听";
    private bool _isReceiving;

    public UdpViewModel(UdpService udpService, IEventAggregator eventAggregator)
    {
        _udpService = udpService;
        _eventAggregator = eventAggregator;
        SendCommand = new DelegateCommand(Send, CanSend);
        StartReceiveCommand = new DelegateCommand(StartReceive, CanStartReceive);
        StopReceiveCommand = new DelegateCommand(StopReceive, () => IsReceiving);
    }

    public string TargetHost
    {
        get => _targetHost;
        set
        {
            if (SetProperty(ref _targetHost, value))
            {
                SendCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string TargetPort
    {
        get => _targetPort;
        set
        {
            if (SetProperty(ref _targetPort, value))
            {
                SendCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public string ListenPort
    {
        get => _listenPort;
        set
        {
            if (SetProperty(ref _listenPort, value))
            {
                StartReceiveCommand.RaiseCanExecuteChanged();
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

    public bool IsReceiving
    {
        get => _isReceiving;
        private set
        {
            if (SetProperty(ref _isReceiving, value))
            {
                StartReceiveCommand.RaiseCanExecuteChanged();
                StopReceiveCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand SendCommand { get; }

    public DelegateCommand StartReceiveCommand { get; }

    public DelegateCommand StopReceiveCommand { get; }

    private bool CanSend()
    {
        return !string.IsNullOrWhiteSpace(TargetHost)
            && TryGetPort(TargetPort, out _)
            && !string.IsNullOrWhiteSpace(Message);
    }

    private bool CanStartReceive()
    {
        return !IsReceiving && TryGetPort(ListenPort, out _);
    }

    private async void Send()
    {
        if (!TryGetPort(TargetPort, out int port))
        {
            Status = "目标端口必须在 1 到 65535 之间。";
            return;
        }

        try
        {
            string content = Message;
            await _udpService.SendAsync(TargetHost.Trim(), port, content, CancellationToken.None);
            PublishLog("发送", $"{TargetHost.Trim()}:{port}", content);
            Message = string.Empty;
        }
        catch (Exception exception)
        {
            Status = $"发送失败：{exception.Message}";
            PublishLog("系统", "UDP", Status);
        }
    }

    private void StartReceive()
    {
        if (!TryGetPort(ListenPort, out int port))
        {
            Status = "监听端口必须在 1 到 65535 之间。";
            return;
        }

        try
        {
            _udpService.StartReceive(port);
            _receiveCancellation = new CancellationTokenSource();
            IsReceiving = true;
            Status = $"正在监听 UDP 端口 {port}";
            PublishLog("系统", $"0.0.0.0:{port}", Status);
            _ = ReceiveLoopAsync(_receiveCancellation.Token);
        }
        catch (Exception exception)
        {
            Status = $"监听失败：{exception.Message}";
            PublishLog("系统", "UDP", Status);
            StopReceive();
        }
    }

    private void StopReceive()
    {
        _receiveCancellation?.Cancel();
        _udpService.StopReceive();
        IsReceiving = false;
        Status = "已停止 UDP 监听";
        PublishLog("系统", "UDP", Status);
    }

    private async Task ReceiveLoopAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var result = await _udpService.ReceiveAsync(cancellationToken);
                string content = Encoding.UTF8.GetString(result.Buffer);
                PublishLog("接收", result.RemoteEndPoint.ToString(), content);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            Status = $"接收失败：{exception.Message}";
            PublishLog("系统", "UDP", Status);
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                _udpService.StopReceive();
                IsReceiving = false;
            }
        }
    }

    private static bool TryGetPort(string value, out int port)
    {
        return int.TryParse(value, out port) && port is > 0 and <= 65535;
    }

    private void PublishLog(string direction, string endpoint, string content)
    {
        _eventAggregator.GetEvent<LogEntryEvent>().Publish(
            new LogEntry(DateTime.Now, "UDP", direction, endpoint, content));
    }
}
