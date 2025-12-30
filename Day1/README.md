Install Required Packages:

pip install fastapi uvicorn requests mcp

Docker Setup for Ollama:

create dockerfile

docker build -t ollama-local .

docker run -d --name ollama -p 11434:11434 -v ollama_data:/root/.ollama ollama/ollama


docker exec -it ollama ollama pull tinyllama


curl http://localhost:11434/api/tags

Run:
uvicorn chat:app --reload 