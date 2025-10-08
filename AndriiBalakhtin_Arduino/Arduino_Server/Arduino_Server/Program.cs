//By Andrii Balakhtin

using System.Net;
using System.Net.Sockets;
using System.Text;
using System.IO.Ports;

class ArduinoServer
{
    static SerialPort? arduino;

    static void Main()
    {
        try
        {
            arduino = new SerialPort("COM3", 9600);
            arduino.Open();
            Thread.Sleep(2000);
            Console.WriteLine("Arduino connected on COM3");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Arduino not found: {ex.Message}");
            Console.WriteLine("Running in simulation mode...");
        }

        TcpListener server = new TcpListener(IPAddress.Any, 5000);
        server.Start();
        Console.WriteLine("Server started on port 5000");
        Console.WriteLine("Waiting for requests...\n");

        while (true)
        {
            TcpClient client = server.AcceptTcpClient();
            string clientIp = ((IPEndPoint)client.Client.RemoteEndPoint!).Address.ToString();

            NetworkStream stream = client.GetStream();
            byte[] buffer = new byte[1024];
            int bytes = stream.Read(buffer, 0, buffer.Length);
            string data = Encoding.ASCII.GetString(buffer, 0, bytes);

            string[] parts = data.Split(',');
            if (parts.Length == 2)
            {
                string cmd = parts[0];
                int value = int.Parse(parts[1]);
                int pin = 2;

                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] IP: {clientIp} | Author: {cmd} | Pin: {pin} | Value: {value}");

                if (arduino != null && arduino.IsOpen)
                {
                    arduino.WriteLine($"{pin},{value}");
                    Console.WriteLine($"Arduino Pin {pin} -> {(value == 1 ? "ON" : "OFF")}\n");
                }
                else
                {
                    Console.WriteLine($"Simulated: LED {(value == 1 ? "ON" : "OFF")}\n");
                }
            }

            client.Close();
        }
    }
}