# Day 2 – LLM Practice (RAG with FastAPI, LangChain, FAISS & Ollama)

## 📚 Install Python Dependencies

Install all required Python packages using `pip`:

```bash
pip install langchain langchain-community faiss-cpu sentence-transformers ollama
```


Make sure the Ollama container is running, then pull the TinyLLaMA model:
```bash
docker exec -it ollama ollama pull tinyllama
```
Test ollama is up or not:
```bash
curl http://localhost:11434/api/tags
```

Run the ingestion script to load and embed documents into FAISS:
```bash
python .\rag\api_ingest.py
```

Run FastAPI Application:
```bash
uvicorn chat:app --reload 
