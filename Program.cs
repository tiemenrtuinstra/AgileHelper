using Amazon;
using Amazon.Bedrock;
using Amazon.Bedrock.Model;
using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;
using System.Text.Json;

namespace AgileHelper;


//"ModelId": "amazon.nova-micro-v1:0",
//"ModelName": "Nova Micro",
//"ModelArn": "arn:aws:bedrock:us-east-1::foundation-model/amazon.nova-micro-v1:0",

class Program
{
    private static readonly RegionEndpoint Region = RegionEndpoint.USEast1;
    private static readonly string ModelId = "us.anthropic.claude-3-7-sonnet-20250219-v1:0";
    //private static readonly string ModelArn = "arn:aws:bedrock:us-east-1::foundation-model/amazon.nova-micro-v1:0";
    private static readonly string UserPrompt = "Describe the purpose of a 'hello world' program in one line.";
    private static readonly AmazonBedrockClient BedrockClient;
    private static readonly AmazonBedrockRuntimeClient BedrockRuntimeClient;

    static Program()
    {
        BedrockClient = new AmazonBedrockClient(Region);
        BedrockRuntimeClient = new AmazonBedrockRuntimeClient(Region);
    }

    static async Task Main(string[] args)
    {

        try
        {
            await ListFoundationModelsAsync();

            //string basePromptFilePath = "BasePrompt.txt";
            //BedRockAgent bedrockAgent = new BedRockAgent(Region, ModelId, basePromptFilePath);
            //await bedrockAgent.StartAgentAsync();

            await SendPromptToModelAsync(ModelId, UserPrompt);
        }
        catch (AmazonBedrockRuntimeException ex)
        {
            Console.WriteLine($"ERROR: Can't invoke '{ModelId}'. Reason: {ex.Message}");
        }

        // Press any key to exit
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    /// <summary>
    /// List foundation models.
    /// </summary>
    private static async Task ListFoundationModelsAsync()
    {
        Console.WriteLine("List foundation models with no filter");

        try
        {
            ListFoundationModelsResponse response = await BedrockClient.ListFoundationModelsAsync(new ListFoundationModelsRequest());

            if (response?.HttpStatusCode == System.Net.HttpStatusCode.OK)
            {
                foreach (var fm in response.ModelSummaries)
                {
                    WriteToConsole(fm);
                }
            }
            else
            {
                Console.WriteLine("Something wrong happened");
            }
        }
        catch (AmazonBedrockException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    /// <summary>
    /// Write the foundation model summary to console.
    /// </summary>
    private static void WriteToConsole(FoundationModelSummary foundationModel)
    {
        var modelInfo = new
        {
            foundationModel.ModelId,
            foundationModel.ModelName,
            foundationModel.ModelArn,
            foundationModel.ProviderName,
            CustomizationsSupported = foundationModel.CustomizationsSupported,
            ResponseStreamingSupported = foundationModel.ResponseStreamingSupported,
            InputModalities = foundationModel.InputModalities,
            OutputModalities = foundationModel.OutputModalities,
            foundationModel.InferenceTypesSupported,
            foundationModel.ModelLifecycle
        };

        string json = JsonSerializer.Serialize(modelInfo, new JsonSerializerOptions { WriteIndented = true });
        Console.WriteLine(json);
    }

    /// <summary>
    /// Sends a prompt to the specified model and displays the response.
    /// </summary>
    private static async Task SendPromptToModelAsync(string modelId, string prompt)
    {
        var request = new ConverseRequest
        {
            ModelId = modelId,
            Messages = new List<Message>
        {
            new Message
            {
                Role = ConversationRole.User,
                Content = new List<ContentBlock>
                {
                    new ContentBlock { Text = prompt }
                }
            }
        },
            InferenceConfig = new InferenceConfiguration
            {
                MaxTokens = 200,
                Temperature = 1,
                TopP = 1
            }
        };

        var response = await BedrockRuntimeClient.ConverseAsync(request);
        var responseText = response?.Output?.Message?.Content?.FirstOrDefault()?.Text;


        Console.WriteLine("\nResponse from the model:");
        Console.WriteLine(responseText ?? "[No response received]");
    }
}