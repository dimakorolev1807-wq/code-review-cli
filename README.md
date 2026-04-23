\# 🔍 Code Review CLI



A command-line tool that performs AI-powered code review of C# files using OpenRouter API.



\## Features



\- Analyzes `.cs` files and returns structured feedback

\- Highlights problems, strengths, and recommendations

\- Saves the review as a `.md` file alongside the source

\- Built with .NET 8



\## Tech Stack



\- \*\*C# / .NET 8\*\*

\- \*\*OpenRouter API\*\* — access to free AI models

\- \*\*OpenAI SDK\*\* — .NET client



\## Usage



```bash

dotnet run -- path/to/YourFile.cs

```



\## Setup



1\. Clone the repository

2\. Get a free API key at \[openrouter.ai](https://openrouter.ai)

3\. Set the environment variable:

```bash

setx OPENROUTER\_API\_KEY "your-key-here"

```

4\. Run the tool

