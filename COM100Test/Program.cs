using System;
using System.IO.Ports;
using System.Text;
using MachineBridge.HardCoded;

namespace COM100Test
{
    public class Program
    {
        public const string START_GAME = "0001";
        public const string CONTINUE_GAME = "0003";
        public const string TYPE_BIG = "0011";
        public const string TYPE_SMALL = "0012";
        public const string TYPE_SINGLE = "0013";
        public const string TYPE_DOUBLE = "0014";

        private static int RandomNumber(string boxType, int previousNum = -1)
        {
            int result = -1;
            var random = new Random();
            while (result == -1 || result == previousNum)
            {
                switch (boxType)
                {
                    case TYPE_BIG:
                        result = random.Next(10, 20);
                        break;
                    case TYPE_SMALL:
                        result = random.Next(0, 10);
                        break;
                    case TYPE_SINGLE:
                        result = (random.Next(0, 10) * 2) + 1;
                        break;
                    case TYPE_DOUBLE:
                        result = random.Next(0, 10) * 2;
                        break;
                    default:
                        return random.Next(0, 20);
                }
            }
            return result;
        }

        static void Main(string[] args)
        {
            try
            {
                var boxId = -1;
                var boxResult1 = -1;
                var boxResult2 = -1;
                var wait = false;
                var port = new SerialPort("COM99");
                port.Open();

                Console.WriteLine("Waiting for connection...");

                while (true)
                {
                    if (port.BytesToRead > 0)
                    {
                        var buffer = new byte[4];
                        port.Read(buffer, 0, buffer.Length);

                        var received = Encoding.ASCII.GetString(buffer);
                        Console.WriteLine(received);

                        if (boxResult1 == -1)
                            boxResult1 = RandomNumber(received);
                        else if (boxResult2 == -1)
                            boxResult2 = RandomNumber(received, boxResult1);

                        wait = received == START_GAME || received == CONTINUE_GAME;

                        byte[] toSend = Encoding.ASCII.GetBytes(
                            received == START_GAME ? $"[{Codes.STARTED}]" : $"[{Codes.CONTINUING}]");
                        port.Write(toSend, 0, toSend.Length);

                        if (wait)
                        {
                            Thread.Sleep(3500);

                            if (boxId >= 2)
                            {
                                boxId = -1;
                                boxResult1 = -1;
                                boxResult2 = -1;
                                toSend = Encoding.ASCII.GetBytes(
                                    $"[{Codes.RUNNING}][{Codes.CONTINUING}]");
                                port.Write(toSend, 0, toSend.Length);
                                Thread.Sleep(3500);
                                toSend = Encoding.ASCII.GetBytes(
                                    $"[{Codes.RUNNING}][{Codes.OVER}][{Codes.CONTINUING}]");
                            }
                            else
                            {
                                boxId++;
                                if (boxId <= 0)
                                {
                                    toSend = Encoding.ASCII.GetBytes($"[{Codes.CONTINUING}]");
                                }
                                else
                                {
                                    toSend = Encoding.ASCII.GetBytes(
                                        $"[{Codes.RUNNING}][0{boxId}{(boxId == 1 ? boxResult1 : boxResult2):D2}][{Codes.CONTINUING}]");
                                }
                            }
                            port.Write(toSend, 0, toSend.Length);
                            wait = false;
                        }
                    }

                    Thread.Sleep(50);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex}");
            }
            Console.ReadKey();
        }
    }
}
