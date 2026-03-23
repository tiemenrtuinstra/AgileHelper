using Amazon;
using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AgileHelper;

public class BedRockAgent
{
    private readonly AmazonBedrockRuntimeClient _runtimeClient;
    private readonly string _modelId;
    private readonly List<Message> _conversationHistory;
    private readonly string systemPrompt;

    public BedRockAgent(RegionEndpoint region, string modelId, string basePromptFilePath)
    {
        _runtimeClient = new AmazonBedrockRuntimeClient(region);
        _modelId = modelId;
        _conversationHistory = new List<Message>();

        // Load the base prompt from the file
        systemPrompt = File.ReadAllText($"../../../{basePromptFilePath}");

        Console.WriteLine("Welcome to EpicMakerLabDay Agent! Type 'exit' to quit.");

        Console.WriteLine($"basepromt: {systemPrompt}");
        Console.WriteLine($"model Id: {_modelId}");
        //_conversationHistory.Add(new Message
        //{
        //    Role = ConversationRole.Assistant,
        //    Content = new List<ContentBlock> { new ContentBlock { Text = basePrompt } }
        //});
    }

    /// <summary>
    /// Starts the agent interaction loop.
    /// </summary>
    public async Task StartAgentAsync()
    {


        while (true)
        {
            Console.Write("\nYou: ");
            string userInput = Console.ReadLine();

            if (string.Equals(userInput, "exit", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine("Goodbye!");
                break;
            }

            string response = await SendPromptAsync(userInput);
            Console.WriteLine($"\nAgent: {response}");
        }
    }

    /// <summary>
    /// Sends a user prompt to the model and returns the response.
    /// </summary>
    /// <param name="prompt">The user input to send to the model.</param>
    /// <returns>The model's response.</returns>
    private async Task<string> SendPromptAsync(string prompt)
    {
        // Add user input to conversation history
        _conversationHistory.Add(new Message
        {
            Role = ConversationRole.User,
            Content = new List<ContentBlock> { new ContentBlock { Text = prompt } }
        });

        var request = new ConverseRequest
        {
            ModelId = _modelId,
            System = new List<SystemContentBlock>()
                {
                    new SystemContentBlock()
                    {
                        Text = systemPrompt
                    }
                },
            Messages = _conversationHistory,
            //InferenceConfig = new InferenceConfiguration
            //{
            //    MaxTokens = 512,
            //    Temperature = 0.5f,
            //    TopP = 0.9f
            //}
        };

        try
        {
            var response = await _runtimeClient.ConverseAsync(request);
            var responseText = response?.Output?.Message?.Content?.FirstOrDefault()?.Text;

            // Add model response to conversation history
            if (!string.IsNullOrEmpty(responseText))
            {
                _conversationHistory.Add(new Message
                {
                    Role = ConversationRole.Assistant,
                    Content = new List<ContentBlock> { new ContentBlock { Text = responseText } }
                });
            }

            return responseText ?? "[No response received]";
        }
        catch (AmazonBedrockRuntimeException ex)
        {
            return $"[Error: {ex.Message}]";
        }
    }

    /// <summary>
    /// Clears the conversation history.
    /// </summary>
    public void ResetConversation()
    {
        _conversationHistory.Clear();
        Console.WriteLine("Conversation history has been reset.");
    }
}
