![.NET](https://img.shields.io/badge/.NET-9.0-blueviolet?logo=dotnet)

# AI System Tools Automation Demo

This project is a proof-of-concept showing how **Ollama**, **MCP (Model Context Protocol)**, and **Microsoft.Extensions.AI (MEAI)** can work together with a custom **SystemTools MCP server** to let an AI **interact directly with the file system**.

![Output](docs/Output.JPG "Output")

---

## 🚀 Features
- Uses **Ollama** (local LLM) for natural language understanding  
- Integrates **MCP (Model Context Protocol)** to expose **SystemTools** (create, read, write, list files/folders)  
- Orchestrated by **Microsoft.Extensions.AI (MEAI)** for AI-driven function calls  
- Demonstrates **local AI automation** without cloud dependency  
- Example actions:
  - Create folders  
  - List directories  
  - Write files  
  - Generate code (e.g., Hello World in C#)  
  - Get the **current time**  
  - Get **current weather** for a specified location  

---

## 🛠 Requirements
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- [Ollama](https://ollama.ai) installed locally  
    - Model: `llama3.1:8b` (or other compatible Ollama models that can call tools)  


---

## 📚 Running the Project
1. **Start Ollama** with your chosen model (`llama3.1:8B`):
```bash
ollama run llama3.1:8b
```
2. Clone the project

```bash
git clone https://github.com/ahedfi/AiSamples.git
cd AiSamples
```
3. Run the **MCP server**

```bash
dotnet run --project Sample.MCP.Server/Sample.MCP.Server.csproj
```

4. Run the **console client** that interacts with the AI:
```bash
dotnet run --project Sample.Client.Console/Sample.Client.Console.csproj
```