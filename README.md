# ShopInventory

Короткий опис: Застосунок для обліку товарів малого магазину, який допомагає власнику вести облік залишків, цін та кількості товарів в одному місці.

## MVP features

- Додати товар (назва, кількість, ціна)
- Переглянути список товарів
- Редагувати товар
- Видалити товар
- Пошук товарів за назвою

## AI features (planned)

- AI-1: З тексту накладної виділяє позиції товарів із кількістю
- AI-2: Відповідає на запитання за описами товарів
- AI-3: За запитом «Що дозамовити?» перевіряє залишки й створює замовлення

## Technologies

- Client: C# (ASP.NET Core MVC)
- Server: C# (ASP.NET Core)
- Database: SQLite (Entity Framework Core)
- AI: OpenAI API (LLM)

## How to run

Will be added later.
## AI-1 (Ollama)

Для запуску AI-1 (розбір тексту накладної) потрібно встановити Ollama та завантажити модель:

```bash
ollama pull qwen3:4b-instruct
## AI-2 (RAG, PostgreSQL + pgvector)
Запуск бази даних (контейнер `ragdb-shop`):
```bash
docker run -d --name ragdb-shop -e POSTGRES_PASSWORD=postgres -p 5433:5432 pgvector/pgvector:pg17
docker exec ragdb-shop psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"
docker exec ragdb-shop psql -U postgres -c "CREATE TABLE record_embeddings (record_id int PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"