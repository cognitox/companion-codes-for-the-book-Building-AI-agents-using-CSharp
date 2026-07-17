// Building AI Agents Using C#
// Chapter 9: Planning, Reasoning, and Multi-Step Workflows
// Section 9.3 — Bounding the Loop: Preventing Runaway Agents
// Reference: Chapter 9, §9.3
// ----------------------------------------------------------------------

const int maxSteps = 8;
int step = 0;

while (step++ < maxSteps)
{
    var completion = await client.CompleteChatAsync(messages, options);

    if (completion.FinishReason == ChatFinishReason.ToolCalls)
    {
        messages.Add(new AssistantChatMessage(completion));
        foreach (var call in completion.ToolCalls)
            messages.Add(new ToolChatMessage(call.Id,
                await registry.DispatchAsync(call)));
        continue;
    }

    return completion.Content[0].Text; // final answer
}

// Safety net: we ran out of steps without finishing.
return "I wasn't able to complete this within the allowed steps. " +
       "Please narrow the request or try again.";
