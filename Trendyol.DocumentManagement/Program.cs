using System.Text.Encodings.Web;
using System.Text.Json;
using Trendyol.DocumentManagement.Application.CommandHandlers;
using Trendyol.DocumentManagement.Application.Dtos;
using Trendyol.DocumentManagement.Application.Dtos.Command;
using Trendyol.DocumentManagement.Domain.Abstractions;
using Trendyol.DocumentManagement.Infrastructure.Persistence;
using Trendyol.DocumentManagement.Infrastructure.Utilities;


var nodeRepository = new InMemoryNodeRepository();
var clock = new FakeClock();
var documentManagementService = new DocumentManagementService(nodeRepository, clock);


var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,
    WriteIndented = true,
    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
};

if (args.Length == 2)
{
    RunBatchMode(args[0], args[1]);
}
else
{
    RunInteractiveMode();
}

void RunBatchMode(string inputTxtFile, string outputTxtFile)
{
    if (!File.Exists(inputTxtFile))
    {
        Console.WriteLine("Input file not found.");
        return;
    }

    var lines = File.ReadAllLines(inputTxtFile);
    using var writer = new StreamWriter(outputTxtFile, append: false);

    foreach (var line in lines)
    {
        if (string.IsNullOrWhiteSpace(line))
            continue;

        var result = ExecuteCommand(line);
        var output = JsonSerializer.Serialize(result, jsonOptions);
        writer.WriteLine(output);
    }

    Console.WriteLine($"Batch completed. Output written to '{outputTxtFile}'.");
}

void RunInteractiveMode()
{
    Console.WriteLine("Document Management Console");
    Console.WriteLine("Type 'exit' to quit.");
    Console.WriteLine("----------------------------------");

    while (true)
    {
        Console.Write("> ");
        var line = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(line))
            continue;

        if (line.Equals("exit", StringComparison.OrdinalIgnoreCase))
            break;

        var result = ExecuteCommand(line);
        Console.WriteLine(JsonSerializer.Serialize(result, jsonOptions));
    }

    Console.WriteLine("Bye 👋");
}

ResultCommandDto ExecuteCommand(string rawInput)
{
    try
    {
        var normalizedLine = InputJsonNormalizer.Normalize(rawInput);
        using var normalizedLineObject = JsonDocument.Parse(normalizedLine);

        var getCommand = normalizedLineObject.RootElement.GetProperty("command").GetString()?.Trim() ?? "";
        var getPayload = normalizedLineObject.RootElement.GetProperty("payload");

        return getCommand switch
        {
            "list" => documentManagementService.List(
                JsonSerializer.Deserialize<ListPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "create" => documentManagementService.Create(
                JsonSerializer.Deserialize<CreatePayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "set-content" => documentManagementService.SetContent(
                JsonSerializer.Deserialize<SetContentPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "get-content" => documentManagementService.GetContent(
                JsonSerializer.Deserialize<GetContentPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "delete" => documentManagementService.Delete(
                JsonSerializer.Deserialize<DeletePayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "move" => documentManagementService.Move(
                JsonSerializer.Deserialize<MovePayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "set-policy" => documentManagementService.SetPolicy(
                JsonSerializer.Deserialize<SetPolicyPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "approve" => documentManagementService.Approve(
                JsonSerializer.Deserialize<StatusPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "reject" => documentManagementService.Reject(
                JsonSerializer.Deserialize<StatusPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            "make-draft" => documentManagementService.MakeDraft(
                JsonSerializer.Deserialize<StatusPayloadDto>(getPayload.GetRawText(), jsonOptions)!
            ),
            _ => new ResultCommandDto { Result = false, Message = "Unknown command." }
        };
    }
    catch (Exception ex)
    {
        return new ResultCommandDto
        {
            Result = false,
            Message = ex.Message
        };
    }
}
