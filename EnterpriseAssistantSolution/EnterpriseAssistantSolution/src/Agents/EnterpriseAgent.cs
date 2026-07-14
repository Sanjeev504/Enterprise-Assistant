namespace EnterpriseAssistant.Api.Agents;
 using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;

public class EnterpriseAgent {   

var agent =
    new AzureOpenAIClient(
        new Uri(configuration["OpenAI:Endpoint"]),
        new DefaultAzureCredential())
    .GetResponsesClient("gpt-4o")
    .AsAIAgent(
        name: "EnterpriseAssistant",
        instructions:
        """
        You are an enterprise assistant.

        You can:
        - Query SQL
        - Generate Reports
        - Send Emails

        Always use tools when data is required.
        """);
}

