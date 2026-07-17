// Building AI Agents Using C#
// Chapter 15: Performance, Cost, and Reliability Optimisation
// Section 15.3 — Model Routing: Right-Sizing Each Call
// Reference: Chapter 15, §15.3
// ----------------------------------------------------------------------

enum TaskComplexity { Simple, Complex }

string PickModel(TaskComplexity complexity) => complexity switch
{
    TaskComplexity.Simple  => "gpt-4o-mini",   // cheap and fast
    TaskComplexity.Complex => "gpt-4o",        // powerful, pricier
    _ => "gpt-4o-mini"
};

// Use a cheap model to classify, then the right model to answer.
// A multi-agent system (Chapter 11) can assign different models per agent.
