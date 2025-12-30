from mcp.server.fastmcp import FastMCP

# Create MCP server
mcp = FastMCP("calculator-mcp")

# Define tools
@mcp.tool()
def add(a: int, b: int) -> int:
    """Add two numbers"""
    return a + b

@mcp.tool()
def multiply(a: int, b: int) -> int:
    """Multiply two numbers"""
    return a * b

# No need for serve() — MCP CLI will start the server
