using Microsoft.Agents.AI;
using OllamaSharp;

const string model = "deepseek-r1:8b";
const string ollamaUri = "http://localhost:11434";
const string agentInstructions = "Eres un agente muy gracioso y eres muy bueno contando chistes";

var client = new OllamaApiClient(new Uri(ollamaUri), model);

var agent = new ChatClientAgent(
    chatClient: client,
    instructions: agentInstructions,
    name: "JokeBot");

var prompt = "Cuéntame un chiste sobre programadores";

// Stream first request
await foreach (var message in agent.RunStreamingAsync(prompt))
{
    Console.Write(message);
}

Console.WriteLine();

// Stream second request
await foreach (var message in agent.RunStreamingAsync(prompt))
{
    Console.Write(message);
}

Console.WriteLine();
