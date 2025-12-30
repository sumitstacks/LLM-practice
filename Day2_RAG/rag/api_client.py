import requests

import urllib3

urllib3.disable_warnings(urllib3.exceptions.InsecureRequestWarning)

def fetch_api_data():
    url = "https://localhost:44307/Tech"
    response = requests.get(url,  verify=False)
    response.raise_for_status()
    return response.json()
