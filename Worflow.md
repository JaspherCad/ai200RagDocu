# Program Flow:
1: The user uploads pdf document to chatbot
    -   CONTROLLER LAYER:
        -   The controller will receive stream of the uploaded pdf file --> to Azure Blob Storage
        -   The controller returns 201 Receive status (to avoid API Timeout)


    -   Azure Function:
        -   Event Driver service that listens to AZURE BLOB STORAGE: 
        -   Once the upload is done, the azure function will handle that BLOB PDF to be
            -   Use PDF PIG or any to read the text from the uploaded PDF (extract)
            -   Chunks the long string into manageable length token (e.g 800 per chunks and 200 for left over to avoid chopping of context)
            -   Loop that List of String to turn it into List of DocumentChunk (The class that have Vector? Embeddings)
            -   Store the Vector Embeddings into Azure PostgreSQL 
            -   That's the final goal! Now Update the user about the successful database update (can be database boolean like dragonPay OR websocket)
        
    -   CONTROLLER LAYER:
        -   The chat field is now going to open its text field to receive questions about the uploaded pdf file
        -   Receive the raw string to Service Layer

    -   SERVICE LAYER:
        -   Receives the raw string then convert it into Vector Embeddings (No Chunking required)
        -   Use that Vectorized Question to find the Closest Cosine through 
        var chunks = await _dbContext.DocumentChunks
            .Where(c => c.DocumentId == currentDocumentId) 
            .OrderBy(c => c.Embedding.L2Distance(questionVector))
            .Take(3)
            .ToListAsync();
        -   Get the Highest Top 3 Chunks
        -   // Generate final answer using OpenAI Chat (send that 3 chunks, raw user question)



    -   SERVICE LAYER: OpenAI Chat (send that 3 chunks, raw user question)
        -   



2: Chatbot opens chat space for questions about the uploaded file


3: User receives the Chatbot response