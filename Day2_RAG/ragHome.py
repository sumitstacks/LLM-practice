from fastapi import FastAPI
from rag.query import ask_ai

app = FastAPI()

@app.post("/codeLanguage")
def LanguageDescription(question: str):
    answer = ask_ai(question)
    return answer