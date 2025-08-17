# 🏦 Accelerated Banking Calculator
This project simulates an **accelerated banking strategy** using a mortgage and overdraft account.  
It consists of two parts:  

- **Backend** → .NET REST API  
- **Frontend** → Angular web application  

## 🚀 Run with Docker

### 1. Prerequisites
- Install [Docker Desktop](https://www.docker.com/products/docker-desktop) (Mac, Windows, Linux).  
- Verify installation:  
  ```bash
  docker --version
  ```

---

### 2. Build Docker images
From the project root:

```bash
# Build backend image
docker build -t accelerated-banking-app-backend ./backend

# Build frontend image
docker build -t accelerated-banking-app-frontend ./frontend
```

---

### 3. Run containers
```bash
# Start backend (API) on port 8080
docker run -d --name backend -p 8080:80 accelerated-banking-app-backend

# Start frontend (UI) on port 80
docker run -d --name frontend -p 80:80 accelerated-banking-app-frontend
```

- Open the app in your browser → **http://localhost**  
- Backend Swagger → **http://localhost:8080/swagger**

---

### 4. Stop & remove containers
```bash
docker stop backend frontend
docker rm backend frontend
```

---

### 5. Run with Docker Compose (Optional)
Instead of running two containers manually, use `docker-compose.yml`:

```yaml
version: "3.8"
services:
  backend:
    build: ./backend
    container_name: backend
    ports:
      - "8080:80"

  frontend:
    build: ./frontend
    container_name: frontend
    ports:
      - "80:80"
    depends_on:
      - backend
```

Run everything:
```bash
docker compose up --build
```

Stop:
```bash
docker compose down
```

---

## 6. Run Locally (Without Docker)

### Backend (.NET API)

1. Install [.NET SDK](https://dotnet.microsoft.com/download)
2. Navigate to the backend folder:
   ```sh
   cd backend/AcceleratedBanking.Api
   ```
3. Restore dependencies:
   ```sh
   dotnet restore
   ```
4. Build the project:
   ```sh
   dotnet build
   ```
5. Run the API:
   ```sh
   dotnet run --project AcceleratedBanking.Api/AcceleratedBanking.Api.csproj
   ```
6. The API will be available at `http://localhost:5000` or as configured in `launchSettings.json`.

### Frontend (Angular App)

1. Install [Node.js](https://nodejs.org/) and [npm](https://www.npmjs.com/)
2. Navigate to the frontend folder:
   ```sh
   cd frontend
   ```
3. Install dependencies:
   ```sh
   npm install
   ```
4. Build the app:
   ```sh
   ng build
   ```
5. Start the development server:
   ```sh
   ng serve
   ```
6. Open your browser at `http://localhost:4200`
---

