using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;

class Program
{
    static void Main()
    {
        var listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        var s = listener.AcceptTcpClient().GetStream();
        var r = new StreamReader(s);
        var w = new StreamWriter(s);
        w.AutoFlush = true;
        Thread sender = new Thread( () =>
        {
            while (true)
            {
                string line = r.ReadLine();
                Console.WriteLine($"Клиент: {line}");
            }
        }
        );
        sender.Start();
        while (true)
        {
            w.WriteLine(Console.ReadLine());
        }
    }
}