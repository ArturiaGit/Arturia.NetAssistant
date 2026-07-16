# Arturia.NetAssistant

一个面向本地开发与联调的 Windows 网络通信调试工具，支持 TCP 文本收发、单客户端 TCP 监听、UDP 收发以及统一通信日志查看。

适合用于确认目标 IP 和端口是否可达、模拟通信对端、验证 TCP/UDP 文本消息收发，以及排查连接被拒绝、服务未监听或端口配置错误等问题。

## 功能

- TCP 客户端：连接指定主机与端口，双向发送和接收 UTF-8 文本。
- TCP 服务端：在本地端口监听一个客户端连接，并与其进行文本收发。
- UDP 通信：配置目标主机、目标端口和本地监听端口，两个实例可互发 UDP 数据报。
- 通信日志：统一查看时间、协议、方向、端点和内容；支持复制选中内容与清空日志。

## 界面预览

### TCP 客户端

![TCP 客户端](docs/images/tcp-client.png)

### TCP 服务端

![TCP 服务端](docs/images/tcp-server.png)

### UDP 通信

![UDP 通信](docs/images/udp.png)

### 通信日志

![通信日志](docs/images/communication-log.png)

## 运行环境

- Windows 10 或 Windows 11 x64
- .NET 8 SDK（仅源码运行需要）

## 获取方式

### 便携版

从 [v0.1.0 Release](https://github.com/ArturiaGit/Arturia.NetAssistant/releases/tag/v0.1.0) 下载 [Arturia.NetAssistant-v0.1.0-win-x64.zip](https://github.com/ArturiaGit/Arturia.NetAssistant/releases/download/v0.1.0/Arturia.NetAssistant-v0.1.0-win-x64.zip)，解压后直接运行 `Arturia.NetAssistant.exe`。

该便携包为 Windows x64 自包含版本，无需预先安装 .NET 运行时。

### 源码运行

如需从源码运行，请安装 .NET 8 SDK 后执行：

```powershell
dotnet build Arturia.NetAssistant.sln
dotnet run --project Arturia.NetAssistant/Arturia.NetAssistant.csproj
```

## 使用说明

### TCP 双实例收发

1. 启动两个 Arturia.NetAssistant 实例。
2. 在实例 A 打开“TCP 服务端”，将监听端口设为 `9000`，点击“开始监听”。
3. 在实例 B 打开“TCP 客户端”，将主机地址设为 `127.0.0.1`、端口设为 `9000`，点击“连接”。
4. 两端连接成功后，在“发送消息”中输入文本并点击“发送文本”。
5. 需要结束时，客户端点击“断开”，服务端点击“停止监听”。

### UDP 双实例收发

启动两个实例后，按下表配置并分别点击“开始监听”。

| 配置项 | 实例 A | 实例 B |
| --- | --- | --- |
| 监听端口 | `9000` | `9001` |
| 目标主机 | `127.0.0.1` | `127.0.0.1` |
| 目标端口 | `9001` | `9000` |

两端均处于监听状态后，在任一实例输入消息并点击“发送文本”，另一端会收到该 UDP 数据报。

### 连接远程服务

在“TCP 客户端”或“UDP 通信”的目标主机字段中填写服务端的内网 IP 或公网 IP，再填写服务实际监听的端口即可。使用远程地址前，请确认服务已启动，且防火墙、安全组、NAT 或 FRP 映射允许对应的 TCP/UDP 流量通过。

“TCP 服务端”页面用于让本机监听端口，不用于主动连接远程服务。

### 通信日志

“通信日志”页面记录当前运行期间的系统状态、发送和接收事件。每条记录包含时间、协议、方向、端点和内容；选择记录后可复制内容，也可以清空当前日志。

日志仅保存在内存中，关闭应用后不会保留。

## 当前限制

- 仅支持 Windows。
- 仅处理 UTF-8 文本，不支持 Hex 或二进制报文编辑。
- TCP 服务端仅接受一个客户端连接。
- 不提供抓包、HTTP 调试、持久化日志或数据库存储能力。

## 技术栈

- .NET 8
- WPF
- Prism.DryIoc

## 许可证

本项目采用 [MIT License](LICENSE) 开源。
