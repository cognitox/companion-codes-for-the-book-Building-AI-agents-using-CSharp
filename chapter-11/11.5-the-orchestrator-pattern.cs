// Building AI Agents Using C#
// Chapter 11: Building Multi-Agent Systems
// Section 11.5 — The Orchestrator Pattern
// Reference: Chapter 11, §11.5
// ----------------------------------------------------------------------

// Wrap each specialist as a tool the orchestrator can call.
AgentTool ResearchTool(SpecialistAgent a) => new()
{
    Definition = ChatTool.CreateFunctionTool(
        "research", "Gather key facts on a topic. Input: the topic string.",
        BinaryData.FromString(
            """{ "type":"object","properties":{"topic":{"type":"string"}},
                 "required":["topic"] }""")),
    ExecuteAsync = async argsJson =>
    {
        using var doc = JsonDocument.Parse(argsJson);
        string topic = doc.RootElement.GetProperty("topic").GetString()!;
        return await a.RunAsync(topic);
    }
};

registry.Register(ResearchTool(researcher));
registry.Register(WriteTool(writer));
registry.Register(EditTool(editor));

// The orchestrator is itself an agent whose "tools" are other agents.
