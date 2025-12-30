from fastapi import FastAPI
import ollama

app = FastAPI()

@app.post("/chat")
def ask(question: str):
    response = ollama.chat(
        model="tinyllama",
        messages=[{"role": "user", "content": question}]
    )
    return {"answer": response["message"]["content"]}