# Day 1 – LLM Practice (FastAPI + Ollama)

This project demonstrates a basic setup for interacting with a local Large Language Model (LLM) using **FastAPI** and **Ollama**, running inside Docker.

---

## 📦 Prerequisites

Ensure the following tools are installed on your system:

- Python 3.9 or higher  
- Docker  
- Git  

---

## 📚 Install Required Python Packages

Install all required dependencies using `pip`:

```bash
pip install fastapi uvicorn requests mcp
```

Docker Setup for Ollama:

create dockerfile and Build Docker Image:
```bash
docker build -t ollama-local .
docker run -d --name ollama -p 11434:11434 -v ollama_data:/root/.ollama ollama/ollama
docker exec -it ollama ollama pull tinyllama

curl http://localhost:11434/api/tags

```

Run:
```bash
uvicorn chat:app --reload
```
