# Gemini GenAI Demo (.NET 8 + Docker)

Simple example with two containers:

- **GeminiServer** → for Google Gemini API
- **GeminiClient** → Razor Page frontend to send prompts and display results

---

##  Setup

### 1. Create `.env` in `GeminiServer/`
Add your API key:
```
GEMINI_API_KEY=AIzaSyYourKeyHere
```

### 2. Build and start everything
```
docker compose up --build
```

- **Server** on `http://localhost:8090`
- **Client** on `http://localhost:8080`


### 3. Use the web UI
Open:  
 [http://localhost:8080](http://localhost:8080)

Enter a prompt and click **Send** or **Use demo prompt**.

- If Gemini API is overloaded (HTTP 503), try again later.
