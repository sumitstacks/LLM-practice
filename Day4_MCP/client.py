from mcp.client import MCPClient

# Connect to the running MCP server
client = MCPClient(label="calculator-mcp")

# Call tools
print("Add Result:", client.add(a=10, b=25))
print("Multiply Result:", client.multiply(a=5, b=6))
