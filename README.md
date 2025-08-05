# AI Research Agent (.NET)

This is a C# .NET 8 Console Application that demo the functionality AI Research Agent. It includes:

- SQLite-based research plan storage  
- Pluggable tool system (store, get, delete)  
- Agent framework to simulate AI-like interactions  
- Easily extendable to support OpenAI or Brave API calls  

---

## Project Structure
AiResearchAgent/
├── Program.cs # Main entry point
├── Models/ # POCOs for data
├── Data/ # SQLite database logic
├── Tools/ # Tools usable by agents
├── Agents/ # Base and domain-specific agents
├── .env # Environment variables (excluded from Git)
├── .gitignore
└── README.md

