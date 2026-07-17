// Building AI Agents Using C#
// Chapter 11: Building Multi-Agent Systems
// Section 11.4 — Building a Pipeline
// Reference: Chapter 11, §11.4
// ----------------------------------------------------------------------

var researcher = new SpecialistAgent("Researcher",
    "You gather and list the key facts and talking points on a topic. " +
    "Output a concise bullet list. Do not write prose.", client);

var writer = new SpecialistAgent("Writer",
    "You write a clear, engaging article from the bullet points provided. " +
    "Aim for four short paragraphs.", client);

var editor = new SpecialistAgent("Editor",
    "You improve clarity, fix errors, and tighten the writing. " +
    "Return only the final polished text.", client);

string topic = "The benefits of async programming in C#";

string research = await researcher.RunAsync(topic);
string draft    = await writer.RunAsync(research);
string final    = await editor.RunAsync(draft);

Console.WriteLine(final);
