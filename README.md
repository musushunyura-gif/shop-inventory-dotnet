# ShopInventory

A small store inventory web app for tracking products, parsing invoices with AI, answering product questions via RAG, and managing stock with an AI agent.

![Main screen](docs/screenshots/main.png)

## Features
- CRUD for products: create, view, edit, delete, sort by quantity.
- AI-1 (invoice parsing): extracts product items (`name`, `quantity`, `price`) from invoice text via Ollama + structured JSON output.
- AI-2 (RAG): embeds products with `embeddinggemma`, stores vectors in PostgreSQL + pgvector, answers user questions with source references.
- AI-3 (agent): tool-calling agent with `get_today`, `list_low_stock`, and `update_quantity` (validates non-negative quantity; no delete tool).

## Tech stack
C#, .NET 10, ASP.NET Core MVC, Entity Framework Core, SQLite, PostgreSQL + pgvector, Docker, Ollama (Qwen3-4B-Instruct, EmbeddingGemma), Microsoft Agent Framework, xUnit, rate limiting & HTTP resilience.

## How to run
1. Start the vector database:
   ```bash
   docker run -d --name ragdb-shop -e POSTGRES_PASSWORD=postgres -p 5433:5432 pgvector/pgvector:pg17
   docker exec ragdb-shop psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"
   docker exec ragdb-shop psql -U postgres -c "CREATE TABLE record_embeddings (record_id int PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"