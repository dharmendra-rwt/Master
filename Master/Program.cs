using System.Diagnostics;
using System.IO.Pipes;
using System.Text;

Random random = new Random();

int target = random.Next(1, 1001);

int attempts = 0;

DateTime startTime = DateTime.Now;

List<Process> agents = new();

for (int i = 1; i <= 3; i++)
{
    Process p =
    Process.Start(
    @"C:\Users\dharmendra\source\repos\Master\Agent\bin\Debug\net10.0\Agent.exe",
    "Agent" + i);

    agents.Add(p);
}

while (true)
{
    Console.WriteLine("Master waiting...");

    using var pipe =
    new NamedPipeServerStream(
        "GamePipe",
        PipeDirection.In);

    pipe.WaitForConnection();

    byte[] buffer = new byte[1024];

    int bytesRead =
    pipe.Read(buffer, 0, buffer.Length);

    string message =
    Encoding.UTF8.GetString(
        buffer,
        0,
        bytesRead);

    string[] parts =
    message.Split(':');

    string agentName =
    parts[0];

    int guess =
    int.Parse(parts[1]);

    attempts++;

    Console.WriteLine("Agent: " + agentName);

    Console.WriteLine(
        "Received guess: " + guess);

    Console.WriteLine(
        "Target: " + target);

    if (guess == target)
    {
        TimeSpan totalTime =
        DateTime.Now - startTime;

        Console.WriteLine();

        Console.WriteLine(
        "===== FINAL RESULT =====");

        Console.WriteLine(
        "Winner: " + agentName);

        Console.WriteLine(
        "Winning guess: " + guess);

        Console.WriteLine(
        "Total attempts: " + attempts);

        Console.WriteLine(
        "Time: "
        + totalTime.TotalMilliseconds
        + " ms");


        foreach (var a in agents)
        {
            if (!a.HasExited)
            {
                a.Kill();
            }
        }

        break;
    }

    Console.WriteLine(
    "Wrong guess");

    Console.WriteLine();
}