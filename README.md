# Building AI Agents Using C# — Code Samples

This folder contains every code sample from the book, organised by chapter and section.

Each file begins with a header comment citing its **chapter and section reference** so you can
locate the surrounding explanation in the book. (Word page numbers are computed at render time
and are not stored in the source, so samples are referenced by chapter and section number.)

**Total samples: 89**

## Contents

### Chapter 2: AI Agent Architecture and Core Concepts

| Section | Topic | File | Language |
|---|---|---|---|
| 2.2 | The Model: A Stateless Text Function | [`2.2-the-model-a-stateless-text-function.cs`](chapter-02/2.2-the-model-a-stateless-text-function.cs) | csharp |
| 2.4 | The Orchestration Loop in Detail | [`2.4-the-orchestration-loop-in-detail.cs`](chapter-02/2.4-the-orchestration-loop-in-detail.cs) | csharp |

### Chapter 3: Setting Up the C# Development Environment

| Section | Topic | File | Language |
|---|---|---|---|
| 3.3 | Creating Your First Project | [`3.3-creating-your-first-project.sh`](chapter-03/3.3-creating-your-first-project.sh) | bash |
| 3.3 | Creating Your First Project | [`3.3-creating-your-first-project-2.xml`](chapter-03/3.3-creating-your-first-project-2.xml) | xml |
| 3.5 | Storing Secrets Safely | [`3.5-storing-secrets-safely.sh`](chapter-03/3.5-storing-secrets-safely.sh) | bash |
| 3.6 | Installing the Packages We Need | [`3.6-installing-the-packages-we-need.sh`](chapter-03/3.6-installing-the-packages-we-need.sh) | bash |
| 3.7 | Your First Program: Saying Hello to a Model | [`3.7-your-first-program-saying-hello-to-a-model.cs`](chapter-03/3.7-your-first-program-saying-hello-to-a-model.cs) | csharp |

### Chapter 4: Working with Large Language Models from C#

| Section | Topic | File | Language |
|---|---|---|---|
| 4.1 | The Chat Completion, Revisited | [`4.1-the-chat-completion-revisited.cs`](chapter-04/4.1-the-chat-completion-revisited.cs) | csharp |
| 4.2 | Holding a Conversation | [`4.2-holding-a-conversation.cs`](chapter-04/4.2-holding-a-conversation.cs) | csharp |
| 4.3 | Controlling the Model with Parameters | [`4.3-controlling-the-model-with-parameters.cs`](chapter-04/4.3-controlling-the-model-with-parameters.cs) | csharp |
| 4.4 | Streaming Responses | [`4.4-streaming-responses.cs`](chapter-04/4.4-streaming-responses.cs) | csharp |
| 4.5 | Getting Structured Output | [`4.5-getting-structured-output.cs`](chapter-04/4.5-getting-structured-output.cs) | csharp |
| 4.5 | Getting Structured Output | [`4.5-getting-structured-output-2.cs`](chapter-04/4.5-getting-structured-output-2.cs) | csharp |
| 4.6 | Handling Errors and Rate Limits | [`4.6-handling-errors-and-rate-limits.cs`](chapter-04/4.6-handling-errors-and-rate-limits.cs) | csharp |

### Chapter 5: Prompt Engineering for Agentic Applications

| Section | Topic | File | Language |
|---|---|---|---|
| 5.2 | The Anatomy of a Strong System Prompt | [`5.2-the-anatomy-of-a-strong-system-prompt.txt`](chapter-05/5.2-the-anatomy-of-a-strong-system-prompt.txt) | text |
| 5.3 | Being Specific: The Golden Rule | [`5.3-being-specific-the-golden-rule.txt`](chapter-05/5.3-being-specific-the-golden-rule.txt) | text |
| 5.4 | Few-Shot Examples: Showing, Not Just Telling | [`5.4-few-shot-examples-showing-not-just-telling.txt`](chapter-05/5.4-few-shot-examples-showing-not-just-telling.txt) | text |
| 5.5 | Chain-of-Thought: Asking the Model to Reason | [`5.5-chain-of-thought-asking-the-model-to-reason.txt`](chapter-05/5.5-chain-of-thought-asking-the-model-to-reason.txt) | text |
| 5.6 | Delimiting and Structuring Input | [`5.6-delimiting-and-structuring-input.txt`](chapter-05/5.6-delimiting-and-structuring-input.txt) | text |
| 5.8 | Keeping Prompts Maintainable in Code | [`5.8-keeping-prompts-maintainable-in-code.cs`](chapter-05/5.8-keeping-prompts-maintainable-in-code.cs) | csharp |

### Chapter 6: Building Your First C# AI Agent

| Section | Topic | File | Language |
|---|---|---|---|
| 6.2 | Defining Configuration | [`6.2-defining-configuration.cs`](chapter-06/6.2-defining-configuration.cs) | csharp |
| 6.3 | The Agent Class | [`6.3-the-agent-class.cs`](chapter-06/6.3-the-agent-class.cs) | csharp |
| 6.4 | Wiring It Up in Program.cs | [`6.4-wiring-it-up-in-program-cs.cs`](chapter-06/6.4-wiring-it-up-in-program-cs.cs) | csharp |
| 6.5 | Making It Feel Responsive with Streaming | [`6.5-making-it-feel-responsive-with-streaming.cs`](chapter-06/6.5-making-it-feel-responsive-with-streaming.cs) | csharp |

### Chapter 7: Memory, State, and Conversation History

| Section | Topic | File | Language |
|---|---|---|---|
| 7.2 | The Context Window Problem | [`7.2-the-context-window-problem.cs`](chapter-07/7.2-the-context-window-problem.cs) | csharp |
| 7.2 | The Context Window Problem | [`7.2-the-context-window-problem-2.cs`](chapter-07/7.2-the-context-window-problem-2.cs) | csharp |
| 7.3 | Counting Tokens So You Stay in Budget | [`7.3-counting-tokens-so-you-stay-in-budget.cs`](chapter-07/7.3-counting-tokens-so-you-stay-in-budget.cs) | csharp |
| 7.4 | Persisting Conversations | [`7.4-persisting-conversations.cs`](chapter-07/7.4-persisting-conversations.cs) | csharp |
| 7.5 | Long-Term Memory: Remembering Facts About the User | [`7.5-long-term-memory-remembering-facts-about-the-user.cs`](chapter-07/7.5-long-term-memory-remembering-facts-about-the-user.cs) | csharp |

### Chapter 8: Tool Calling and Function Invocation

| Section | Topic | File | Language |
|---|---|---|---|
| 8.2 | Describing a Tool to the Model | [`8.2-describing-a-tool-to-the-model.cs`](chapter-08/8.2-describing-a-tool-to-the-model.cs) | csharp |
| 8.3 | The Actual C# Function | [`8.3-the-actual-c-function.cs`](chapter-08/8.3-the-actual-c-function.cs) | csharp |
| 8.4 | The Tool-Use Loop | [`8.4-the-tool-use-loop.cs`](chapter-08/8.4-the-tool-use-loop.cs) | csharp |
| 8.4 | The Tool-Use Loop | [`8.4-the-tool-use-loop-2.cs`](chapter-08/8.4-the-tool-use-loop-2.cs) | csharp |
| 8.5 | Making Tools Reusable | [`8.5-making-tools-reusable.cs`](chapter-08/8.5-making-tools-reusable.cs) | csharp |

### Chapter 9: Planning, Reasoning, and Multi-Step Workflows

| Section | Topic | File | Language |
|---|---|---|---|
| 9.2 | The ReAct Pattern: Reason, Then Act, Repeat | [`9.2-the-react-pattern-reason-then-act-repeat.txt`](chapter-09/9.2-the-react-pattern-reason-then-act-repeat.txt) | text |
| 9.3 | Bounding the Loop: Preventing Runaway Agents | [`9.3-bounding-the-loop-preventing-runaway-agents.cs`](chapter-09/9.3-bounding-the-loop-preventing-runaway-agents.cs) | csharp |
| 9.4 | Explicit Planning for Complex Tasks | [`9.4-explicit-planning-for-complex-tasks.cs`](chapter-09/9.4-explicit-planning-for-complex-tasks.cs) | csharp |
| 9.6 | Reflection: Letting the Agent Check Its Own Work | [`9.6-reflection-letting-the-agent-check-its-own-work.cs`](chapter-09/9.6-reflection-letting-the-agent-check-its-own-work.cs) | csharp |

### Chapter 10: Retrieval-Augmented Generation with C#

| Section | Topic | File | Language |
|---|---|---|---|
| 10.3 | Embeddings: Turning Meaning into Numbers | [`10.3-embeddings-turning-meaning-into-numbers.cs`](chapter-10/10.3-embeddings-turning-meaning-into-numbers.cs) | csharp |
| 10.4 | Chunking Your Documents | [`10.4-chunking-your-documents.cs`](chapter-10/10.4-chunking-your-documents.cs) | csharp |
| 10.5 | The Vector Store | [`10.5-the-vector-store.cs`](chapter-10/10.5-the-vector-store.cs) | csharp |
| 10.6 | Building the Ingestion Pipeline | [`10.6-building-the-ingestion-pipeline.cs`](chapter-10/10.6-building-the-ingestion-pipeline.cs) | csharp |
| 10.7 | Answering with Retrieved Context | [`10.7-answering-with-retrieved-context.cs`](chapter-10/10.7-answering-with-retrieved-context.cs) | csharp |

### Chapter 11: Building Multi-Agent Systems

| Section | Topic | File | Language |
|---|---|---|---|
| 11.3 | An Agent as a Reusable Class | [`11.3-an-agent-as-a-reusable-class.cs`](chapter-11/11.3-an-agent-as-a-reusable-class.cs) | csharp |
| 11.4 | Building a Pipeline | [`11.4-building-a-pipeline.cs`](chapter-11/11.4-building-a-pipeline.cs) | csharp |
| 11.5 | The Orchestrator Pattern | [`11.5-the-orchestrator-pattern.cs`](chapter-11/11.5-the-orchestrator-pattern.cs) | csharp |

### Chapter 12: Integrating Agents with APIs, Databases, and Files

| Section | Topic | File | Language |
|---|---|---|---|
| 12.2 | Dependency Injection for Tools | [`12.2-dependency-injection-for-tools.cs`](chapter-12/12.2-dependency-injection-for-tools.cs) | csharp |
| 12.3 | Calling a Web API as a Tool | [`12.3-calling-a-web-api-as-a-tool.cs`](chapter-12/12.3-calling-a-web-api-as-a-tool.cs) | csharp |
| 12.4 | Querying a Database as a Tool | [`12.4-querying-a-database-as-a-tool.cs`](chapter-12/12.4-querying-a-database-as-a-tool.cs) | csharp |
| 12.5 | Reading and Writing Files as Tools | [`12.5-reading-and-writing-files-as-tools.cs`](chapter-12/12.5-reading-and-writing-files-as-tools.cs) | csharp |
| 12.6 | Registering Real Tools with the Agent | [`12.6-registering-real-tools-with-the-agent.cs`](chapter-12/12.6-registering-real-tools-with-the-agent.cs) | csharp |

### Chapter 13: Security, Identity, and Safe Agent Design

| Section | Topic | File | Language |
|---|---|---|---|
| 13.2 | Prompt Injection: The Signature Agent Vulnerability | [`13.2-prompt-injection-the-signature-agent-vulnerability.txt`](chapter-13/13.2-prompt-injection-the-signature-agent-vulnerability.txt) | text |
| 13.4 | Identity: Acting as the Right User | [`13.4-identity-acting-as-the-right-user.cs`](chapter-13/13.4-identity-acting-as-the-right-user.cs) | csharp |
| 13.6 | Output Validation and Content Safety | [`13.6-output-validation-and-content-safety.cs`](chapter-13/13.6-output-validation-and-content-safety.cs) | csharp |

### Chapter 14: Testing, Debugging, and Evaluating AI Agents

| Section | Topic | File | Language |
|---|---|---|---|
| 14.2 | Unit-Testing Tools with Fakes | [`14.2-unit-testing-tools-with-fakes.cs`](chapter-14/14.2-unit-testing-tools-with-fakes.cs) | csharp |
| 14.3 | Evaluating the Model's Output | [`14.3-evaluating-the-model-s-output.cs`](chapter-14/14.3-evaluating-the-model-s-output.cs) | csharp |
| 14.3 | Evaluating the Model's Output | [`14.3-evaluating-the-model-s-output-2.cs`](chapter-14/14.3-evaluating-the-model-s-output-2.cs) | csharp |
| 14.4 | Debugging Agents: Read the Trace | [`14.4-debugging-agents-read-the-trace.cs`](chapter-14/14.4-debugging-agents-read-the-trace.cs) | csharp |

### Chapter 15: Performance, Cost, and Reliability Optimisation

| Section | Topic | File | Language |
|---|---|---|---|
| 15.3 | Model Routing: Right-Sizing Each Call | [`15.3-model-routing-right-sizing-each-call.cs`](chapter-15/15.3-model-routing-right-sizing-each-call.cs) | csharp |
| 15.4 | Caching Repeated Work | [`15.4-caching-repeated-work.cs`](chapter-15/15.4-caching-repeated-work.cs) | csharp |
| 15.5 | Parallelism with async/await | [`15.5-parallelism-with-async-await.cs`](chapter-15/15.5-parallelism-with-async-await.cs) | csharp |
| 15.6 | Reliability: Retries and Backoff with Polly | [`15.6-reliability-retries-and-backoff-with-polly.cs`](chapter-15/15.6-reliability-retries-and-backoff-with-polly.cs) | csharp |

### Chapter 16: Deploying C# AI Agents to the Cloud

| Section | Topic | File | Language |
|---|---|---|---|
| 16.1 | From Console to Web Service | [`16.1-from-console-to-web-service.sh`](chapter-16/16.1-from-console-to-web-service.sh) | bash |
| 16.2 | Registering Services and Configuration | [`16.2-registering-services-and-configuration.cs`](chapter-16/16.2-registering-services-and-configuration.cs) | csharp |
| 16.3 | Designing the Endpoints | [`16.3-designing-the-endpoints.cs`](chapter-16/16.3-designing-the-endpoints.cs) | csharp |
| 16.3 | Designing the Endpoints | [`16.3-designing-the-endpoints-2.cs`](chapter-16/16.3-designing-the-endpoints-2.cs) | csharp |
| 16.5 | Containerizing with Docker | [`16.5-containerizing-with-docker.txt`](chapter-16/16.5-containerizing-with-docker.txt) | docker |
| 16.5 | Containerizing with Docker | [`16.5-containerizing-with-docker-2.sh`](chapter-16/16.5-containerizing-with-docker-2.sh) | bash |
| 16.7 | Health Checks and Readiness | [`16.7-health-checks-and-readiness.cs`](chapter-16/16.7-health-checks-and-readiness.cs) | csharp |

### Chapter 17: Observability and Monitoring for Production Agents

| Section | Topic | File | Language |
|---|---|---|---|
| 17.3 | Structured Logging | [`17.3-structured-logging.cs`](chapter-17/17.3-structured-logging.cs) | csharp |
| 17.4 | Distributed Tracing with OpenTelemetry | [`17.4-distributed-tracing-with-opentelemetry.cs`](chapter-17/17.4-distributed-tracing-with-opentelemetry.cs) | csharp |
| 17.4 | Distributed Tracing with OpenTelemetry | [`17.4-distributed-tracing-with-opentelemetry-2.cs`](chapter-17/17.4-distributed-tracing-with-opentelemetry-2.cs) | csharp |
| 17.5 | Metrics That Matter for Agents | [`17.5-metrics-that-matter-for-agents.cs`](chapter-17/17.5-metrics-that-matter-for-agents.cs) | csharp |

### Chapter 19: Building Agents with Semantic Kernel

| Section | Topic | File | Language |
|---|---|---|---|
| 19.2 | Getting Started | [`19.2-getting-started.sh`](chapter-19/19.2-getting-started.sh) | bash |
| 19.2 | Getting Started | [`19.2-getting-started-2.cs`](chapter-19/19.2-getting-started-2.cs) | csharp |
| 19.3 | Plugins: Tools, the Easy Way | [`19.3-plugins-tools-the-easy-way.cs`](chapter-19/19.3-plugins-tools-the-easy-way.cs) | csharp |
| 19.4 | Automatic Function Calling | [`19.4-automatic-function-calling.cs`](chapter-19/19.4-automatic-function-calling.cs) | csharp |
| 19.5 | Prompt Templates and Functions | [`19.5-prompt-templates-and-functions.cs`](chapter-19/19.5-prompt-templates-and-functions.cs) | csharp |
| 19.6 | Memory and Filters | [`19.6-memory-and-filters.cs`](chapter-19/19.6-memory-and-filters.cs) | csharp |

### Appendix A: Ten Mistakes That Make AI Agents Fail in Production

| Section | Topic | File | Language |
|---|---|---|---|
| A.1 | Mistake One: Ignoring Prompt Injection | [`a.1-mistake-one-ignoring-prompt-injection.cs`](appendix-a/a.1-mistake-one-ignoring-prompt-injection.cs) | csharp |
| A.2 | Mistake Two: Trusting Hallucinations | [`a.2-mistake-two-trusting-hallucinations.cs`](appendix-a/a.2-mistake-two-trusting-hallucinations.cs) | csharp |
| A.3 | Mistake Three: Letting the Context Overflow | [`a.3-mistake-three-letting-the-context-overflow.cs`](appendix-a/a.3-mistake-three-letting-the-context-overflow.cs) | csharp |
| A.4 | Mistake Four: Uncontrolled Cost Explosions | [`a.4-mistake-four-uncontrolled-cost-explosions.cs`](appendix-a/a.4-mistake-four-uncontrolled-cost-explosions.cs) | csharp |
| A.5 | Mistake Five: Allowing Infinite Tool Loops | [`a.5-mistake-five-allowing-infinite-tool-loops.cs`](appendix-a/a.5-mistake-five-allowing-infinite-tool-loops.cs) | csharp |
| A.6 | Mistake Six: Flying Blind Without Observability | [`a.6-mistake-six-flying-blind-without-observability.cs`](appendix-a/a.6-mistake-six-flying-blind-without-observability.cs) | csharp |
| A.7 | Mistake Seven: Neglecting Latency | [`a.7-mistake-seven-neglecting-latency.cs`](appendix-a/a.7-mistake-seven-neglecting-latency.cs) | csharp |
| A.8 | Mistake Eight: Shipping Without Evaluation | [`a.8-mistake-eight-shipping-without-evaluation.cs`](appendix-a/a.8-mistake-eight-shipping-without-evaluation.cs) | csharp |
| A.9 | Mistake Nine: Granting Unbounded Permissions | [`a.9-mistake-nine-granting-unbounded-permissions.cs`](appendix-a/a.9-mistake-nine-granting-unbounded-permissions.cs) | csharp |
| A.10 | Mistake Ten: Weak Prompt Design | [`a.10-mistake-ten-weak-prompt-design.cs`](appendix-a/a.10-mistake-ten-weak-prompt-design.cs) | csharp |

