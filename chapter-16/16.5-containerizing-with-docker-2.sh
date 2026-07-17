# Building AI Agents Using C#
# Chapter 16: Deploying C# AI Agents to the Cloud
# Section 16.5 — Containerizing with Docker
# Reference: Chapter 16, §16.5
# ----------------------------------------------------------------------

docker build -t agent-api .
docker run -p 8080:8080 -e OpenAI__ApiKey="sk-..." agent-api
