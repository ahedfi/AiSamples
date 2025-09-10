using Microsoft.Extensions.AI;
using ModelContextProtocol.Client;
using Sample.Client.Console.Tools;

IChatClient client =
    new OllamaChatClient(new Uri("http://localhost:11434/"), "llama3.1:8b")
        .AsBuilder()
        .UseFunctionInvocation()
        .Build();

string urlToRemoteServer = "http://localhost:5177";
SseClientTransport clientTransport = new(new SseClientTransportOptions
{
    Name = "RemoteServer",
    TransportMode = HttpTransportMode.StreamableHttp,
    Endpoint = new Uri(urlToRemoteServer),
});

IMcpClient mcpClient = await McpClientFactory.CreateAsync(clientTransport);
var mcpTools = await mcpClient.ListToolsAsync();

var chatOptions = new ChatOptions
{
    Instructions = "You are File Manager that can create and list files and folders. " +
                   $"When you create files and folder you need to give the full path based" +
                   $"on this root folder: C:\\Projects",
    Tools =
    [
        AIFunctionFactory.Create(LocalTool.GetCurrentTime),
        AIFunctionFactory.Create(LocalTool.GetWeather),
        .. mcpTools
    ]
};

List<ChatMessage> chatHistory = new();

// Show banner once at start
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("======================================");
Console.WriteLine("      Ollama AI Chat Console v1.0     ");
Console.WriteLine("======================================");
Console.ResetColor();
Console.WriteLine("  Type /exit to quit\n");

while (true)
{
    // === USER PROMPT ===
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("\n┌──────────────────────────────── User Prompt ─────────────────────────────────────┐");
    Console.Write(" > ");
    Console.ResetColor();

    var userPrompt = Console.ReadLine();
    if (string.IsNullOrWhiteSpace(userPrompt))
        continue;

    if (userPrompt.Equals("/exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Exiting chat...");
        Console.ResetColor();
        break;
    }

    chatHistory.Add(new ChatMessage(ChatRole.User, userPrompt));

    // === AI RESPONSE ===
    Console.ForegroundColor = ConsoleColor.DarkGray;
    Console.WriteLine("└──────────────────────────────────────────────────────────────────────────────────┘");
    Console.WriteLine($"AI Response [{DateTime.Now:HH:mm:ss}]");
    Console.ResetColor();

    var response = string.Empty;
    Console.ForegroundColor = ConsoleColor.Yellow;

    await foreach (var item in client.GetStreamingResponseAsync(chatHistory, chatOptions))
    {
        Console.Write(item.Text);
        response += item.Text;
    }

    Console.ResetColor();
    Console.WriteLine("\n────────────────────────────────────");

    chatHistory.Add(new ChatMessage(ChatRole.Assistant, response));
}