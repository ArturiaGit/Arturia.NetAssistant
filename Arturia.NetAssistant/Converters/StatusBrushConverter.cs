using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Arturia.NetAssistant.Converters;

public sealed class StatusBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string status = value as string ?? string.Empty;
        string resourceKey = GetResourceKey(status, parameter as string);

        return Application.Current.FindResource(resourceKey);
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }

    private static string GetResourceKey(string status, string? variant)
    {
        bool isError = status.Contains("失败", StringComparison.Ordinal) || status.Contains("必须", StringComparison.Ordinal);
        bool isSuccess = status.StartsWith("已连接", StringComparison.Ordinal)
            || status.StartsWith("客户端已连接", StringComparison.Ordinal)
            || status.StartsWith("已断开", StringComparison.Ordinal)
            || status.StartsWith("已停止", StringComparison.Ordinal);

        return variant == "Background"
            ? isError ? "ErrorBackgroundBrush" : isSuccess ? "SuccessBackgroundBrush" : "InfoBackgroundBrush"
            : isError ? "ErrorBrush" : isSuccess ? "SuccessBrush" : "PrimaryBrush";
    }
}
