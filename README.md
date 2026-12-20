Gemini .NET Agent Starter (Structured Enterprise Extraction)

A lightweight C# / .NET reference starter demonstrating how to integrate the Google Gemini API into enterprise workflows to convert unstructured business emails or invoice text into validated JSON models.

🏗️ Architecture

text
Unstructured Text ─► C# Prompt Orchestrator ─► Google Gemini REST API (JSON Schema) ─► Validated C# DTO
Use code with caution.

✨ Highlights

• Strict JSON Output: Uses responseMimeType: "application/json" to guarantee deterministic parsing for downstream ERP/SQL pipelines.
• Resilient HTTP Client: Clean HttpClient integration with timeout handling and environment-based API key security.

🚀 Quick Start

1. Set your environment variable:cmd
set GEMINI_API_KEY=your-api-key-here
Use code with caution.
2. Run the project:cmd
dotnet run --project src/GeminiDocumentAgent
Use code with caution.

👤 Author

Abdus Salam — Senior .NET & AI Solutions Architect | LinkedIn: https://www.linkedin.com/in/abdus-salam-726b5041/