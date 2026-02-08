## Important Note

This repository houses the main backend service of my internship capstone project from Trimble (2023). **This codebase has since been refactored** to incorporate industry best practices and architectural improvements learned through professional experience in Software and AI Engineering.

Note: Expect workflow failures; the codebase is legacy, and the required Azure infrastructure is no longer active.


# AI Chatbot Service POC - Refactored Edition

A .NET 7 minimal API for a chatbot service utilizing Azure OpenAI and Azure Cognitive Search for natural language processing and semantic search capabilities.

## Features

- **11 REST API Endpoints** for chat operations and user authentication
- **Azure OpenAI Integration** with multi-turn conversation support
- **Azure Cognitive Search** for context-aware responses (RAG pattern)
- **Natural Language to SQL** conversion
- **User Management** with secure authentication
- **Production-Ready Response Format** with comprehensive error handling

## Endpoints:

1. Submits a question to the Azure openAI service and returns the response from the LLM.
"/Chat/Question"

2. Submits a question to the Azure openAI service with a limited context provided by the Azure Cognitive Search
service, in this case the Spectrum documentation DB, and subsequently returns the response from the LLM.
"/Chat/Question/HelpFiles"

3. Submits a question to the Azure openAI service with a limited context provided by the Azure Cognitive Search
service, in this case the HR management vista documentation,and subsequently returns the response from the LLM.
"/Chat/Question/HRVista"

4. Submits a question to the Azure openAI service with a limited context provided by the Azure Cognitive Search
service, in this case the vectorized Spectrum documentation DB,and subsequently returns the response from the LLM.
"/Chat/Question/HelpFilesVector"

5. Retrieves information from Azure Cognitive Search, search result is added to prompt and submitted to the Azure openAI service
"/Chat/Manual/HelpFiles"

6. Submits a question to the Azure openAI service with a limited context provided by the Azure Cognitive Search 
service, in this case the Spectrum client DB, and subsequently returns the response from the LLM.
"/Chat/Question/SpectrumVendors"

7. Retrieves information from Azure Cognitive Search, search result is added to prompt and submitted to the Azure openAI service
"/Chat/Manual/SpectrumVendors"

8. Create SQL Query from Natural Language
"/Chat/nlp2sql/SpectrumVendors"

9. Create SQL Query from Natural Language and runs the query on DB
"/Chat/Query/SpectrumVendors"

10. Creates a user by providing 3 parameters: Email, User and password, this values are then stored in the DB.
"/Chat/CreateUser"

11. Validates correct credentials from the DB in order to use the chatbot service.
"/Chat/Login"
