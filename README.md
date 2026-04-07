# Price Management Backend

## Prerequisites
- .NET SDK 10
- MySQL 8
- Database `price_management` created

## Run Migrations
```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project PriceManagement.Infrastructure --startup-project PriceManagement.API
```

## Run API
```bash
dotnet run --project PriceManagement.API
```

## Main Endpoints
- `GET /api/items`
- `GET /api/items/{id}`
- `POST /api/items`
- `PUT /api/items/{id}`
- `GET /api/items/{id}/supplier-prices`
- `GET /api/suppliers`
- `GET /api/suppliers/{id}`
- `POST /api/suppliers`
- `PUT /api/suppliers/{id}`
- `GET /api/prices`
- `GET /api/prices/{id}`
- `GET /api/prices/latest`
- `POST /api/prices`
- `PUT /api/prices/{id}`
