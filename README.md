# ShopInventory

A small store inventory web app for tracking products, parsing invoices with AI, answering product questions via RAG, and managing stock with an AI agent.

![Main screen](docs/screenshots/main.png)

## Features
- CRUD for products: create, view, edit, delete, sort by quantity.
- AI-1 (invoice parsing): extracts product items (`name`, `quantity`, `price`) from invoice text.
- AI-2 (RAG): embeds products with `embeddinggemma`, stores vectors in PostgreSQL + pgvector, answers questions with source references.
- AI-3 (agent): tool-calling agent with `get_today`, `list_low_stock`, and `update_quantity` (validates non-negative quantity; no delete tool).
- Validation, unit tests, prompt-injection protection, rate limiting, retries/timeouts, and an `/ai/eval` evaluation set.

## Architecture

```mermaid
flowchart LR
    User[User / Browser] --> App[ASP.NET Core app, .NET 10]
    App --> Agent[Microsoft Agent Framework: AI-1, AI-2, AI-3]
    Agent --> Embed[Ollama embedding model]
    Agent --> LLM[Ollama qwen3:4b-instruct]
    App --> Embed
    App --> Db[(PostgreSQL + pgvector)]