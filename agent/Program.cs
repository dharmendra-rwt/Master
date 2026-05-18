using System.IO.Pipes;
using System.Text;

string agentName;

// Receive Agent1 / Agent2 / Agent3 from Master
if (args.Length > 0)
{
    agentName = args[0];
}
else
{
    agentName = "Unknown";
}

Console.WriteLine("Agent: " + agentName);

while (true)
{
    Console.WriteLine("Agent trying to connect...");

    using var pipe =
        new NamedPipeClientStream(
            ".",
            "GamePipe",
            PipeDirection.Out);

    pipe.Connect();

    Random random = new Random();

    int guess = random.Next(1,1001);

    Console.WriteLine("Connected!");

    Console.WriteLine("Guess: " + guess);

    string message =
        agentName + ":" + guess;

    byte[] data =
        Encoding.UTF8.GetBytes(message);

    pipe.Write(data,0,data.Length);

    Console.WriteLine("Guess sent");

    Thread.Sleep(500);
}