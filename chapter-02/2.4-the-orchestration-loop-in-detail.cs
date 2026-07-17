// Building AI Agents Using C#
// Chapter 2: AI Agent Architecture and Core Concepts
// Section 2.4 — The Orchestration Loop in Detail
// Reference: Chapter 2, §2.4
// ----------------------------------------------------------------------

// Pseudocode for a tool-using agent loop.
messages = [ systemPrompt, userMessage ]

while (true)
{
    response = model.Complete(messages)

    if (response asks to call a tool)
    {
        result = RunTool(response.ToolName, response.ToolArguments)
        messages.Add(response)                 // record what the model asked
        messages.Add(toolMessage(result))      // record the tool's answer
        continue                               // loop again so the model can react
    }
    else
    {
        return response.Content                 // model produced a final answer
    }
}
