# from langchain.schema import Document
from langchain_core.documents import Document

from langchain_community.vectorstores import FAISS
from langchain_community.embeddings import HuggingFaceEmbeddings

from api_client import fetch_api_data

def ingest_api_data():
    api_data = fetch_api_data()

    documents = []
    for item in api_data:
        documents.append(
            Document(
                page_content=item["content"],
                metadata={"title": item["id"]}
            )
        )

    embeddings = HuggingFaceEmbeddings(
        model_name="sentence-transformers/all-MiniLM-L6-v2"
    )

    db = FAISS.from_documents(documents, embeddings)
    db.save_local("faiss_index")

    print("API data indexed successfully")

if __name__ == "__main__":
    ingest_api_data()
