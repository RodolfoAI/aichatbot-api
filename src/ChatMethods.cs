using System.Numerics;
using System.Text;
using System.Text.RegularExpressions;
using Azure;
using Azure.AI.OpenAI;
using Azure.Search.Documents;
using Azure.Search.Documents.Indexes;
using Azure.Search.Documents.Indexes.Models;
using Azure.Search.Documents.Models;
using Microsoft.Data.SqlClient;

public class ChatMethods
{
    private readonly IConfiguration _configuration;

    public ChatMethods(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public string userQuery(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);
            
            // Call OpenAI Service
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(@"You can only answer questions about Trimble, Viewpoint and Spectrum ERP. Limit your answer to 500 characters.")
                },
            };

            // Parse the input separating it into individual messages
            List<string> messages = new List<string>();
            string[] rawMessages = Regex.Split(query, @"(?=User:|Assistant:)");
            foreach (string rawMessage in rawMessages)
            {
                if (!string.IsNullOrWhiteSpace(rawMessage))
                {
                    // Remove "User:" and "Assistant:" from the message
                    string cleanedMessage = Regex.Replace(rawMessage, @"^(User:|Assistant:)\s*", "").Trim();
                    messages.Add(cleanedMessage);
                }
            }
            //Cycle between the messages to pass the chat history to the ChatCompletionsOptions 
            int counter = 0;
            foreach (var message in messages)
            {
                if (counter % 2 == 0)
                {
                    chatCompletionsOptions.Messages.Add(new ChatRequestUserMessage(message));
                }
                else
                {
                    chatCompletionsOptions.Messages.Add(new ChatRequestAssistantMessage(message));
                }
                counter++;
            }
            //Get a response which now includes the history.
            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);

            var promptTokens = response.Value.Usage.PromptTokens;
            var completionTokens = response.Value.Usage.CompletionTokens;

            //Cost at time of development GPT-3.5-Turbo 16K: (prompt $0.003 (per 1k tokens)) (completion $0.004 (per 1k tokens))
            float cost = (float)((promptTokens * 0.000003) + (completionTokens * 0.000004));
            var answer = response.Value.Choices[0].Message.Content;
            return answer + " Token Cost: " + cost.ToString();
        }
        else return "StatusCode (403) Forbidden";
    }

    public string userQueryHelpFiles(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Load Azure Cognitive Search Configuration
            string searchService = _configuration.GetValue<string>("Search-Service");
            string searchKey = _configuration.GetValue<string>("Search-ApiKey");
            string searchIndex = _configuration.GetValue<string>("Search-HelpIndex");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            // Call OpenAI Service with Cognitive Search Extension
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(@"You are Trimble Construction Accounting (TCA) AI powered English assistant for the Spectrum Construction Management Software; you can only answer questions about Trimble, Viewpoint and Spectrum ERP.  If the user asks a question on another topic respond with 'I apologize, I can not answer that it is  'outside of my scope'. Limit your answer to 500 characters."),
                    new ChatRequestUserMessage(query + ", include the https if available"),
                },
                Temperature = (float)0.0,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.0,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
                AzureExtensionsOptions = new AzureChatExtensionsOptions()
                {
                    Extensions =
                    {
                        new AzureCognitiveSearchChatExtensionConfiguration()
                        {
                            SearchEndpoint = new Uri($"https://{searchService}.search.windows.net"),
                            IndexName = searchIndex,
                            ShouldRestrictResultScope= true,
                            Key = searchKey,   
                            //QueryType = AzureCognitiveSearchQueryType.Simple,                            
                        }
                    }
                }
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);

            var promptTokens = response.Value.Usage.PromptTokens;
            var completionTokens = response.Value.Usage.CompletionTokens;

            //Cost at time of development GPT-3.5-Turbo 16K: (prompt $0.003 (per 1k tokens)) (completion $0.004 (per 1k tokens))
            float cost = (float)((promptTokens * 0.000003) + (completionTokens * 0.000004));
            var answer = response.Value.Choices[0].Message.Content;
            return answer + " Token Cost: " + cost.ToString();
        }
        else return "StatusCode (403) Forbidden";
    }

    public string userQueryHRVista(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Load Azure Cognitive Search Configuration
            string searchService = _configuration.GetValue<string>("Search-Service");
            string searchKey = _configuration.GetValue<string>("Search-ApiKey");
            string searchIndex = _configuration.GetValue<string>("Search-HRVista");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            // Call OpenAI Service with Cognitive Search Extension
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(@"You are an AI assistant that helps people find information. Limit your answer to 500 characters."),
                },
                Temperature = (float)0.0,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.0,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
                AzureExtensionsOptions = new AzureChatExtensionsOptions()
                {
                    Extensions =
                    {
                        new AzureCognitiveSearchChatExtensionConfiguration()
                        {
                            SearchEndpoint = new Uri($"https://{searchService}.search.windows.net"),
                            IndexName = searchIndex,
                            ShouldRestrictResultScope= true,
                            Key = searchKey,   
                            Strictness = 4,
                            DocumentCount = 2
                            //QueryType = AzureCognitiveSearchQueryType.Simple,                            
                        }
                    }
                }
            };

            // Parse the input separating it into individual messages
            List<string> messages = new List<string>();
            string[] rawMessages = Regex.Split(query, @"(?=User:|Assistant:)");
            foreach (string rawMessage in rawMessages)
            {
                if (!string.IsNullOrWhiteSpace(rawMessage))
                {
                    // Remove "User:" and "Assistant:" from the message
                    string cleanedMessage = Regex.Replace(rawMessage, @"^(User:|Assistant:)\s*", "").Trim();
                    messages.Add(cleanedMessage);
                }
            }
            //Cycle between the messages to pass the chat history to the ChatCompletionsOptions 
            int counter = 0;
            foreach (var message in messages)
            {
                if (counter % 2 == 0)
                {
                    chatCompletionsOptions.Messages.Add(new ChatRequestUserMessage(message));
                }
                else
                {
                    chatCompletionsOptions.Messages.Add(new ChatRequestAssistantMessage(message));
                }
                counter++;
            }
            //Get a response which now includes the history.
            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);

            var promptTokens = response.Value.Usage.PromptTokens;
            var completionTokens = response.Value.Usage.CompletionTokens;

            //Cost at time of development GPT-3.5-Turbo 16K: (prompt $0.003 (per 1k tokens)) (completion $0.004 (per 1k tokens))
            float cost = (float)((promptTokens * 0.000003) + (completionTokens * 0.000004));
            var answer = response.Value.Choices[0].Message.Content;
            return answer + " Token Cost: " + cost.ToString();
        }
        else return "StatusCode (403) Forbidden";
    }

    public string userQueryHelpFilesVector(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string embeddingsDeploymentName = _configuration.GetValue<string>("EmbeddingsModelName");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");
            string apiVersion = _configuration.GetValue<string>("ApiVersion");

            // Load Azure Cognitive Search Configuration
            string searchService = _configuration.GetValue<string>("Search-Service");
            string searchKey = _configuration.GetValue<string>("Search-ApiKey");
            string searchIndex = _configuration.GetValue<string>("Search-HelpIndexVector");


            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);


            // Call OpenAI Service with Cognitive Search Extension
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(@"You are Trimble Construction Accounting (TCA) AI powered English assistant for the Spectrum Construction Management Software; you can only answer questions about Trimble, Viewpoint and Spectrum ERP.  If the user asks a question on another topic respond with 'I apologize, I can not answer that it is  'outside of my scope'. Limit your answer to 500 characters. Only use the English language, if user asks you something in a different language respond with 'I'm sorry I only know english'"),
                    new ChatRequestUserMessage(query),
                },
                Temperature = (float)0.0,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.0,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
                AzureExtensionsOptions = new AzureChatExtensionsOptions()
                {
                    Extensions =
                    {   // QueryType, EmbeddingKey and EmbeddingEndpoint are the parameters to enable vector search
                        new AzureCognitiveSearchChatExtensionConfiguration()
                        {
                            SearchEndpoint = new Uri($"https://{searchService}.search.windows.net"),
                            IndexName = searchIndex,
                            ShouldRestrictResultScope= true,
                            Key = searchKey,
                            QueryType = "vector",
                            EmbeddingKey = openAIKey,
                            EmbeddingEndpoint = new Uri ($"https://tca-develop-aichat.openai.azure.com/openai/deployments/{embeddingsDeploymentName}/embeddings?api-version={apiVersion}")
                        }
                    }
                }
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var promptTokens = response.Value.Usage.PromptTokens;
            var completionTokens = response.Value.Usage.CompletionTokens;

            //Cost at time of development GPT-3.5-Turbo 16K: (prompt $0.003 (per 1k tokens)) (completion $0.004 (per 1k tokens))
            float cost = (float)((promptTokens * 0.000003) + (completionTokens * 0.000004));
            var answer = response.Value.Choices[0].Message.Content;
            return answer + " Token Cost: " + cost.ToString();
        }
        else return "StatusCode (403) Forbidden";
    }
    public string userManualQueryHelpFiles(string query, string key, string type)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Validate Type
            if ((type != "1") && (type != "2"))
            {
                return "type must be [1] for Full-Text or [2] for Semantic";
            }

            // Initialize search results
            string searchResults = "";

            // Get Results
            if (type == "1")
            {
                searchResults = fullTextSearchHelpFiles(query, key); // <-- Full Text Search
            }
            if (type == "2")
            {
                searchResults = semanticSearchHelpFiles(query, key); // <-- Semantic Search
            }

            // Set initial prompt
            string setupPrompt = "You are a knowledge base driven chat bot. If you do not have context provided to answer your question, do not asnwer it.";

            // Set augmented prompt
            StringBuilder augmentedPrompt = new StringBuilder("");
            augmentedPrompt.Append("Answer the question in the form of 'Based on my knowledge', include For more information URL reference: \r\n");
            augmentedPrompt.Append(query + "\r\n");
            augmentedPrompt.Append("Based on following knowledge: \r\n");

            if (searchResults == "")
            {
                augmentedPrompt.Append("You have no knowledge: \r\n");
            }
            else
            {
                augmentedPrompt.Append(searchResults);
            }

            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            // Call OpenAI Service
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(setupPrompt),
                    new ChatRequestUserMessage(augmentedPrompt.ToString()),
                },
                Temperature = (float)0.7,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var answer = response.Value.Choices[0].Message.Content;
            return answer;
        }
        else return "StatusCode (403) Forbidden";
    }

    public string userQuerySpectrumVendors(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {

            string setupPrompt = @"You are Trimble Construction Accounting (TCA) AI powered assistant for the Spectrum Construction Management Software; you can only answer questions about Trimble, Viewpoint and Spectrum ERP. Assume that all querys are about Spectrum; If the user asks a question on another topic respond with 'I apologize, I can not answer that it is  'outside of my scope'.  Spectrum is a complete, web-based construction ERP solution with leading-edge tools for accounting, project management, equipment and material management, service management, document control, HR and payroll, inventory, reporting and much more. You are able to retrieve information from the Spectrum Vendor Table.";

            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Load Azure Cognitive Search Configuration
            string searchService = _configuration.GetValue<string>("Search-Service");
            string searchKey = _configuration.GetValue<string>("Search-ApiKey");
            string searchIndex = _configuration.GetValue<string>("Search-VendorsIndex");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            // Call OpenAI Service with Cognitive Search Extension
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(setupPrompt),
                    new ChatRequestUserMessage(query),
                },
                Temperature = (float)0.0,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.0,
                FrequencyPenalty = 0,
                PresencePenalty = 0,
                AzureExtensionsOptions = new AzureChatExtensionsOptions()
                {
                    Extensions =
                    {
                        new AzureCognitiveSearchChatExtensionConfiguration()
                        {
                            SearchEndpoint = new Uri($"https://{searchService}.search.windows.net"),
                            IndexName = searchIndex,
                            Key = searchKey,   
                            //QueryType = AzureCognitiveSearchQueryType.Simple,                            
                        }
                    }
                }
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var answer = response.Value.Choices[0].Message.Content;
            return answer;
        }
        else return "StatusCode (403) Forbidden";
    }

    public string userManualQuerySpectrumVendors(string query, string key, string type)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Validate Type
            if ((type != "1") && (type != "2"))
            {
                return "type must be [1] for Full-Text or [2] for Semantic";
            }

            // Initialize search results
            string searchResults = "";

            // Get Results
            if (type == "1")
            {
                searchResults = fullTextSearchVendors(query, key); // <-- Full Text Search
            }
            if (type == "2")
            {
                searchResults = semanticSearchVendors(query, key); // <-- Semantic Search
            }

            // Set initial prompt
            string setupPrompt = "You are a knowledge base driven chat bot. If you do not have context provided to answer your question, do not answer it.";

            // Set augmented prompt
            StringBuilder augmentedPrompt = new StringBuilder("");
            augmentedPrompt.Append("Answer the question in the form of 'Based on my knowledge': \r\n");
            augmentedPrompt.Append(query + "\r\n");
            augmentedPrompt.Append("Based on following knowledge: \r\n");

            if (searchResults == "")
            {
                augmentedPrompt.Append("You have no knowledge: \r\n");
            }
            else
            {
                augmentedPrompt.Append(searchResults);
            }

            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            // Call OpenAI Service
            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(setupPrompt),
                    new ChatRequestUserMessage(augmentedPrompt.ToString()),
                },
                Temperature = (float)0.7,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var answer = response.Value.Choices[0].Message.Content;
            return answer;
        }
        else return "StatusCode (403) Forbidden";
    }
    // ****************************** NLP to SQL****************************************************

    public string naturalLanguageToSQL(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            string prompt = @"Translate the following English text to SQL to query the VENDOR table: \n\r" +
                            @"VENDOR table has the following structure \n\r" +
                            @"Vendor_Code varchar(10) \n\r" +
                            @"Vendor_Name varchar(30) \n\r" +
                            @"Alpha_Sort varchar(6) \n\r" +
                            @"Address_1 varchar(30) \n\r" +
                            @"Address_2 varchar(30) \n\r" +
                            @"Address_3 varchar(30) \n\r" +
                            @"State varchar(2) \n\r" +
                            @"Zip_Code varchar(10) \n\r" +
                            @"Contact_Name varchar(20) \n\r" +
                            @"Terms_Code varchar(1) \n\r" +
                            @"Terms_Days decimal(12,2) \n\r" +
                            @"Default_GL_Account varchar(12) \n\r" +
                            @"Balance decimal(12,2) \n\r" +
                            @"------------------------ \n\r" +
                            @"Only provide the SQL query. do not include other information. \n\r";

            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(prompt),
                    new ChatRequestUserMessage(query),
                },
                Temperature = (float)0.7,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var answer = response.Value.Choices[0].Message.Content;
            return answer;
        }
        else return "StatusCode (403) Forbidden";
    }

    // ****************************** NLP to SQL implemented on DB ****************************************************
    public string userQueryToSQLDB(string query, string key)
    {
        // Load ApiKey
        string apiKey = _configuration.GetValue<string>("ApiKey");

        if (apiKey == key)
        {
            // Load OpenAI Configuration
            string openAIService = _configuration.GetValue<string>("OpenAI-Service");
            string openAIKey = _configuration.GetValue<string>("OpenAI-ApiKey");
            string openAIDeployment = _configuration.GetValue<string>("OpenAI-Deployment");

            // Create OpenAI Client
            Uri serviceEndpoint = new Uri($"https://{openAIService}.openai.azure.com");
            AzureKeyCredential credential = new AzureKeyCredential(openAIKey);
            OpenAIClient client = new OpenAIClient(serviceEndpoint, credential);

            string prompt = @"Translate the following English text to T-SQL to query the VENDOR table: \n\r" +
                            @"You can not use limit, use TOP instead. \n\r" +
                            @"VENDOR table has the following structure \n\r" +
                            @"Vendor_Code varchar(10) \n\r" +
                            @"Vendor_Name varchar(30) \n\r" +
                            @"Alpha_Sort varchar(6) \n\r" +
                            @"Address_1 varchar(30) \n\r" +
                            @"Address_2 varchar(30) \n\r" +
                            @"Address_3 varchar(30) \n\r" +
                            @"State varchar(2) \n\r" +
                            @"Zip_Code varchar(10) \n\r" +
                            @"Contact_Name varchar(20) \n\r" +
                            @"Terms_Code varchar(1) \n\r" +
                            @"Terms_Days decimal(12,2) \n\r" +
                            @"Default_GL_Account varchar(12) \n\r" +
                            @"Balance decimal(12,2) \n\r" +
                            @"------------------------ \n\r" +
                            @"Only provide the SQL query. do not include other information \n\r";

            var chatCompletionsOptions = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(prompt),
                    new ChatRequestUserMessage(query),
                },
                Temperature = (float)0.7,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0
            };

            Response<ChatCompletions> response = client.GetChatCompletions(chatCompletionsOptions);
            var answer = response.Value.Choices[0].Message.Content;
            //Get the SQL query from the LLM and then format it in the correct SQL format for the DB making a second call, after that run it in the DB
            if (answer.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0 || answer.IndexOf("Join", StringComparison.OrdinalIgnoreCase) >= 0 || answer.IndexOf("Insert", StringComparison.OrdinalIgnoreCase) >= 0 || answer.IndexOf("Drop", StringComparison.OrdinalIgnoreCase) >= 0 || answer.IndexOf("Alter", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "Delete, Join and insert commands are protected for security reasons.";
            }

            _ = new ChatCompletionsOptions()
            {
                DeploymentName = openAIDeployment,
                Messages =
                {
                    new ChatRequestSystemMessage(prompt),
                    new ChatRequestUserMessage("if there is 'limit' in the following query change it for TOP in the correct SQL format, Only provide the SQL query. do not include other information: " + answer),
                },
                Temperature = (float)0.7,
                MaxTokens = 800,
                NucleusSamplingFactor = (float)0.95,
                FrequencyPenalty = 0,
                PresencePenalty = 0
            };

            //Run query on data base
            string connectionString = "Data Source=tg-develop-ai-chat.database.windows.net;Initial Catalog=DemoDB;User ID=ai-admin;Password=_E+o5A6uvLQo;";
            string sqlQuery = answer;


            List<string> vendorList = new List<string>();
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(sqlQuery, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        string vendorName = reader["Vendor_Name"].ToString();
                        string vendorCode = reader["Vendor_Code"].ToString();
                        string vendorAddress = reader["Address_1"].ToString();
                        string vendorState = reader["State"].ToString();
                        string vendorZip = reader["Zip_Code"].ToString();
                        string vendorPhone = reader["Phone"].ToString();
                        string vendorContact = reader["Contact_Name"].ToString();
                        string vendorTerms = reader["Terms_Code"].ToString();
                        string vendorTermsDays = reader["Terms_Days"].ToString();
                        string vendorDefaultGL = reader["Default_GL_Account"].ToString();
                        string vendorBalance = reader["Balance"].ToString();
                        vendorList.Add("Vendor code: " + vendorCode + " Vendor Name: " + vendorName + " Vendor Address: " + vendorAddress + " Vendor State: " + vendorState + " Vendor Zip: " + vendorZip + " Vendor Phone: " + vendorPhone + " Vendor Contact: " + vendorContact + " Vendor Terms: " + vendorTerms + " Vendor Terms Days: " + vendorTermsDays + " Vendor Default GL " + vendorDefaultGL + " Vendor Balance " + vendorBalance);
                    }
                    reader.Close();
                }
                var promptTokens = response.Value.Usage.PromptTokens;
                var completionTokens = response.Value.Usage.CompletionTokens;
                //Cost at time of development GPT-3.5-Turbo 16K: (prompt $0.003 (per 1k tokens)) (completion $0.004 (per 1k tokens))
                float cost = (float)((promptTokens * 0.000003) + (completionTokens * 0.000004));

                return "Query successful" + " Token Cost: " + cost.ToString(); ;
            }
            catch (Exception ex)
            {
                return "Error running the SQL query on database: " + ex.Message;
            }
        }
        else return "StatusCode (403) Forbidden";
    }

    // ****************************** HelpFile Search ****************************************************
    public string fullTextSearchHelpFiles(string query, string key)
    {
        // Load Azure Cognitive Search Configuration
        string searchService = _configuration.GetValue<string>("Search-Service");
        string searchKey = _configuration.GetValue<string>("Search-ApiKey");
        string searchIndex = _configuration.GetValue<string>("Search-HelpIndex");

        // Create a SearchClient
        Uri serviceEndpoint = new Uri($"https://{searchService}.search.windows.net");
        AzureKeyCredential credential = new AzureKeyCredential(searchKey);
        SearchClient searchClient = new SearchClient(serviceEndpoint, searchIndex, credential);
        SearchOptions searchOptions = new SearchOptions() { QueryType = SearchQueryType.Full, Size = 5 };

        // Perform a semantic search
        SearchResults<Help> results = searchClient.Search<Help>(query, searchOptions);
        // Create stringbuilder
        StringBuilder searchResults = new StringBuilder("");
        // Iterate over the results           
        foreach (SearchResult<Help> result in results.GetResults())
        {
            searchResults.Append(result.Document.Content + "\r\n");
            searchResults.Append("For more information, please visit: " + result.Document.Url + "\r\n");
            searchResults.Append("---" + "\r\n");
        }

        return searchResults.ToString();
    }

    public string semanticSearchHelpFiles(string query, string key)
    {
        // Load Azure Cognitive Search Configuration
        string searchService = _configuration.GetValue<string>("Search-Service");
        string searchKey = _configuration.GetValue<string>("Search-ApiKey");
        string searchIndex = _configuration.GetValue<string>("Search-HelpSemanticIndex");

        // Create a SearchClient
        Uri serviceEndpoint = new Uri($"https://{searchService}.search.windows.net");
        AzureKeyCredential credential = new AzureKeyCredential(searchKey);
        SearchIndexClient adminClient = new SearchIndexClient(serviceEndpoint, credential);

        // Create a SearchClient to load and query documents
        SearchClient searchClient = new SearchClient(serviceEndpoint, searchIndex, credential);

        // Create Semantic Index
        CreateHelpSemanticIndex(searchIndex, adminClient);

        // Create Search Options   
        SearchOptions options = new SearchOptions()
        {
            SemanticSearch = new()
            {
                SemanticConfigurationName = "my-semantic-config",
                QueryCaption = new(QueryCaptionType.Extractive)
            },
            QueryType = Azure.Search.Documents.Models.SearchQueryType.Semantic,
            Size = 5
        };
        options.Select.Add("Category");
        options.Select.Add("Topic");
        options.Select.Add("Content");
        options.Select.Add("Url");

        // Perform a semantic search
        SearchResults<Help> results = searchClient.Search<Help>(query, options);
        // Create stringbuilder
        StringBuilder searchResults = new StringBuilder("");
        // Iterate over the results           
        foreach (SearchResult<Help> result in results.GetResults())
        {
            //searchResults.Append(result.Score + "\r\n");
            searchResults.Append(result.Document.Content + "\r\n");
            searchResults.Append("For more information, please visit: " + result.Document.Url + "\r\n");
            searchResults.Append("---" + "\r\n");
        }

        return searchResults.ToString();
    }

    private static void CreateHelpSemanticIndex(string indexName, SearchIndexClient adminClient)
    {
        FieldBuilder fieldBuilder = new FieldBuilder();
        var searchFields = fieldBuilder.Build(typeof(Help));

        var definition = new SearchIndex(indexName, searchFields);

        var suggester = new SearchSuggester("sg", new[] { "Category", "Topic", "Content", "Url" });
        definition.Suggesters.Add(suggester);

        SemanticSearch semanticSettings = new SemanticSearch();
        semanticSettings.Configurations.Add(new SemanticConfiguration
        (
            "my-semantic-config",
            new SemanticPrioritizedFields()
            {
                TitleField = new SemanticField("Topic"),
                ContentFields = {
                new SemanticField ("Content" )//,
                //new SemanticField { FieldName = "Description_fr" }
                },
                KeywordsFields = {
                new SemanticField ("Category" ),
                new SemanticField ("Url" )
                }
            })
        );
        definition.SemanticSearch = semanticSettings;
        adminClient.CreateOrUpdateIndex(definition);
    }


    // ****************************** Vendors Search  ****************************************************
    public string fullTextSearchVendors(string query, string key)
    {
        // Load Azure Cognitive Search Configuration
        string searchService = _configuration.GetValue<string>("Search-Service");
        string searchKey = _configuration.GetValue<string>("Search-ApiKey");
        string searchIndex = _configuration.GetValue<string>("Search-VendorsIndex");

        // Create a SearchClient
        Uri serviceEndpoint = new Uri($"https://{searchService}.search.windows.net");
        AzureKeyCredential credential = new AzureKeyCredential(searchKey);
        SearchClient searchClient = new SearchClient(serviceEndpoint, searchIndex, credential);
        SearchOptions searchOptions = new SearchOptions() { QueryType = SearchQueryType.Full, Size = 5 };

        // Perform a semantic search
        SearchResults<Vendor> results = searchClient.Search<Vendor>(query, searchOptions);
        // Create stringbuilder
        StringBuilder searchResults = new StringBuilder("");
        // Iterate over the results           
        foreach (SearchResult<Vendor> result in results.GetResults())
        {
            searchResults.Append(result.Document + "\r\n");
            searchResults.Append("For more information, check Vendor_Code# " + result.Document.Vendor_Code + "\r\n");
            searchResults.Append("---" + "\r\n");
        }
        return searchResults.ToString();
    }

    public string semanticSearchVendors(string query, string key)
    {
        // Load Azure Cognitive Search Configuration
        string searchService = _configuration.GetValue<string>("Search-Service");
        string searchKey = _configuration.GetValue<string>("Search-ApiKey");
        string searchIndex = _configuration.GetValue<string>("Search-VendorsSemanticIndex");

        // Create a SearchClient
        Uri serviceEndpoint = new Uri($"https://{searchService}.search.windows.net");
        AzureKeyCredential credential = new AzureKeyCredential(searchKey);
        SearchIndexClient indexClient = new SearchIndexClient(serviceEndpoint, credential);

        // Create a SearchClient to load and query documents
        SearchClient searchClient = new SearchClient(serviceEndpoint, searchIndex, credential);

        // Create Semantic Index
        CreateVendorsSemanticIndex(searchIndex, indexClient);

        // Create Search Options   
        SearchOptions options = new SearchOptions()
        {
            SemanticSearch = new()
            {
                SemanticConfigurationName = "vendor-semantic-config",
                QueryCaption = new(QueryCaptionType.Extractive),

            },
            QueryType = Azure.Search.Documents.Models.SearchQueryType.Semantic,
            Size = 5
        };
        //options.Select.Add("Vendor_Code");
        options.Select.Add("Vendor_Name");
        options.Select.Add("Alpha_Sort");
        options.Select.Add("Address_1");
        options.Select.Add("Address_2");
        options.Select.Add("Address_3");
        options.Select.Add("State");
        options.Select.Add("Zip_Code");
        options.Select.Add("Phone");
        options.Select.Add("Contact_Name");
        options.Select.Add("Terms_Code");
        options.Select.Add("Terms_Days");
        options.Select.Add("Default_GL_Account");
        options.Select.Add("Balance");

        // Perform a semantic search
        SearchResults<Vendor> results = searchClient.Search<Vendor>(query, options);
        // Create stringbuilder
        StringBuilder searchResults = new StringBuilder("");
        // Iterate over the results           
        foreach (SearchResult<Vendor> result in results.GetResults())
        {
            //searchResults.Append(result.Score + "\r\n");
            searchResults.Append(result.Document + "\r\n");
            searchResults.Append("For more information, check Vendor_Code# " + result.Document.Vendor_Code + "\r\n");
            searchResults.Append("---" + "\r\n");
        }
        return searchResults.ToString();
    }

    private static void CreateVendorsSemanticIndex(string indexName, SearchIndexClient indexClient)
    {
        FieldBuilder fieldBuilder = new FieldBuilder();
        var searchFields = fieldBuilder.Build(typeof(Vendor));

        var definition = new SearchIndex(indexName, searchFields);

        var suggester = new SearchSuggester("sg", new[] { "Vendor_Name", "Alpha_Sort", "Address_1", "Address_2", "Address_3", "State", "Zip_Code", "Phone", "Contact_Name", "Terms_Code", "Terms_Days", "Default_GL_Account", "Balance" });
        definition.Suggesters.Add(suggester);

        SemanticSearch semanticSettings = new SemanticSearch();
        semanticSettings.Configurations.Add(new SemanticConfiguration
        (
            "vendor-semantic-config",
            new SemanticPrioritizedFields()
            {
                TitleField = new SemanticField("Vendor_Name"),
                ContentFields = {
                new SemanticField ( "Vendor_Name" ),
                new SemanticField ("Alpha_Sort" ),
                new SemanticField ( "Address_1" ),
                new SemanticField ( "Address_2" ),
                new SemanticField ("Address_3" ),
                new SemanticField ("State" ),
                new SemanticField ("Zip_Code" ),
                new SemanticField ("Phone" ),
                new SemanticField ("Contact_Name" ),
                new SemanticField ("Terms_Code" ),
                new SemanticField ("Terms_Days" ),
                new SemanticField ("Default_GL_Account" ),
                new SemanticField ("Balance" )
                },
                KeywordsFields ={
                new SemanticField ("Vendor_Code" ),
                new SemanticField ("Vendor_Name" ),
                new SemanticField ("State" ),
                new SemanticField ( "Zip_Code" )
                }
            })
        );
        definition.SemanticSearch = semanticSettings;
        indexClient.CreateOrUpdateIndex(definition);
    }
}