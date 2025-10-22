using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

class Server
{
    static List<(TcpClient client, string userName)> clients = new();
    static List<string> messages = new();

    static async Task Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Сервер запущено...");

        while (true)
        {
            var client = await listener.AcceptTcpClientAsync();
            _ = HandleClientAsync(client);
        }
    }

    static async Task HandleClientAsync(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];

 
        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
        string userName = Encoding.UTF8.GetString(buffer, 0, bytesRead);
        clients.Add((client, userName));
        Console.WriteLine($"Підключився користувач: {userName}");

        while (client.Connected)
        {
            try
            {
                bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                string text = Encoding.UTF8.GetString(buffer, 0, bytesRead);

                if (text == "GET_MESSAGES")
                {
                    string all = string.Join("\n", messages);
                    byte[] data = Encoding.UTF8.GetBytes(all);
                    await stream.WriteAsync(data, 0, data.Length);
                }
                else
                {
                    string msg = $"[{userName}]: {text}";
                    Console.WriteLine(msg);
                    messages.Add(msg);
                }
            }
            catch
            {
                break;
            }
        }

        Console.WriteLine($"Користувач {userName} відключився.");
        clients.RemoveAll(c => c.client == client);
        client.Close();
    }
}
//ClientForm.cs (WinForms)
//using System;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading.Tasks;
//using System.Windows.Forms;

//public class ClientForm : Form
//{
//    TextBox txtName = new TextBox { PlaceholderText = "Ваш нікнейм", Width = 200 };
//    TextBox txtMessage = new TextBox { Top = 30, Width = 200 };
//    Button btnSend = new Button { Text = "Відправити", Left = 210, Width = 100, Top = 30 };
//    Button btnRefresh = new Button { Text = "Оновити", Left = 320, Width = 100, Top = 30 };
//    TextBox txtChat = new TextBox { Top = 70, Width = 420, Height = 200, Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical };

//    TcpClient client;
//    NetworkStream stream;

//    public ClientForm()
//    {
//        Text = "Клієнтський чат";
//        Width = 460; Height = 330;
//        Controls.Add(txtName);
//        Controls.Add(txtMessage);
//        Controls.Add(btnSend);
//        Controls.Add(btnRefresh);
//        Controls.Add(txtChat);

//        btnSend.Click += async (s, e) => await SendMessageAsync();
//        btnRefresh.Click += async (s, e) => await GetMessagesAsync();
//    }

//    protected override async void OnShown(EventArgs e)
//    {
//        base.OnShown(e);
//        try
//        {
//            client = new TcpClient();
//            await client.ConnectAsync("127.0.0.1", 5000);
//            stream = client.GetStream();

//            string name = txtName.Text;
//            if (string.IsNullOrWhiteSpace(name))
//                name = "User_" + new Random().Next(1000, 9999);

//            byte[] nameBytes = Encoding.UTF8.GetBytes(name);
//            await stream.WriteAsync(nameBytes, 0, nameBytes.Length);
//            txtName.Text = name;
//        }
//        catch (Exception ex)
//        {
//            MessageBox.Show("Не вдалося підключитися до сервера: " + ex.Message);
//        }
//    }

//    private async Task SendMessageAsync()
//    {
//        if (stream == null || !client.Connected) return;
//        string msg = txtMessage.Text.Trim();
//        if (msg == "") return;

//        byte[] data = Encoding.UTF8.GetBytes(msg);
//        await stream.WriteAsync(data, 0, data.Length);
//        txtMessage.Clear();
//    }

//    private async Task GetMessagesAsync()
//    {
//        if (stream == null || !client.Connected) return;

//        byte[] data = Encoding.UTF8.GetBytes("GET_MESSAGES");
//        await stream.WriteAsync(data, 0, data.Length);

//        byte[] buffer = new byte[8192];
//        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
//        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

//        txtChat.Text = response;
//    }

//    [STAThread]
//    static void Main()
//    {
//        Application.Run(new ClientForm());
//    }
//}
