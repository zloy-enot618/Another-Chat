using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;

class Program
{
    static void Main()
    {
        var s = new TcpClient("127.0.0.1", 5000).GetStream();
        var r = new StreamReader(s);
        var w = new StreamWriter(s);
        w.AutoFlush = true;
        Thread toget = new Thread( () =>
        {
            while (true)
            {
                Console.WriteLine(r.ReadLine());
            }
        }
        );
        toget.Start();
        while (true)
        {
            w.WriteLine(Console.ReadLine());
        }
    }
}