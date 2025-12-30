Install Python Dependencies:
pip install langchain langchain-community faiss-cpu sentence-transformers ollama


Make sure the Ollama container is running, then pull the TinyLLaMA model:
docker exec -it ollama ollama pull tinyllama


curl http://localhost:11434/api/tags


Run the ingestion script to load and embed documents into FAISS:

python .\rag\api_ingest.py

Run FastAPI Application:
uvicorn chat:app --reload 