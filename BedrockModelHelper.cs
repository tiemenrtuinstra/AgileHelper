using Amazon;
using Amazon.Bedrock;
using Amazon.Bedrock.Model;

namespace AgileHelper;

public static class BedrockModelHelper
{
    public static async Task<Dictionary<string, string>> GetModelIdsAsync()
    {
        var client = new AmazonBedrockClient(RegionEndpoint.EUCentral1);

        try
        {
            // Fetch the list of foundation models
            var listModelsRequest = new ListFoundationModelsRequest();
            var listModelsResponse = await client.ListFoundationModelsAsync(listModelsRequest);

            // Create a dictionary of model names and their IDs
            var modelDictionary = listModelsResponse.ModelSummaries
          .GroupBy(model => model.ModelName.Replace(" ", "").Replace("-", "").Replace(":", ""))
          .ToDictionary(group => group.Key, group => group.First().ModelId);

            return modelDictionary;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while retrieving models: {ex.Message}");
            throw;
        }
    }

    public static async Task PrintEnumAsync()
    {
        var models = await GetModelIdsAsync();

        Console.WriteLine("public enum BedrockModels");
        Console.WriteLine("{");
        foreach (var model in models)
        {
            Console.WriteLine($"    {model.Key} = \"{model.Value}\",");
        }
        Console.WriteLine("}");
    }
}