using System;
using System.Collections.Generic;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace CosmosTriggerDemo;

public class OrderFunction
{
    private readonly ILogger<OrderFunction> _logger;

    public OrderFunction(ILogger<OrderFunction> logger)
    {
        _logger = logger;
    }

    [Function("OrderFunction")]
    public async Task Run([CosmosDBTrigger(
        databaseName: "shopDB",
        containerName: "Orders",
        Connection = "CosmosDbConnection",
        LeaseContainerName = "leases",
        CreateLeaseContainerIfNotExists = false)] IReadOnlyList<Order> input, FunctionContext context)
    {
        if (input != null || input.Count == 0) return;

        foreach (var order in input)
        {
            bool isNewOrder = order.CreatedAt.HasValue
                                && order.CreatedAt.Value > DateTime.UtcNow.AddMinutes(-2);

            if (!isNewOrder)
            {
                _logger.LogInformation($"Skipping update for order {order.Id}");
                continue;
            }

            _logger.LogInformation($"New order detected: {order.Id} -- Sending a confirmation email");

            await sendConfirmationEmailAsync(order);
        }
    }

    private async Task sendConfirmationEmailAsync(Order order)
    {
        var apiKey = Environment.GetEnvironmentVariable("SendGridApiKey");
        var from = Environment.GetEnvironmentVariable("EmailFrom");
        var to = Environment.GetEnvironmentVariable("EmailTo");

        var client = new SendGridClient(apiKey);
        var message = new SendGridMessage
        {

        };

    }
}
