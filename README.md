# Proyecto Arquitectura Hexagonal - Restaurante

Este workspace contiene dos soluciones:

- `backend/Restaurant.Backend.slnx`: API + capas hexagonales (`Domain`, `Application`, `Infrastructure`).
- `frontend/Restaurant.Front.slnx`: Front simple en `HTML/CSS/JS` servido por ASP.NET.

## Flujo implementado

1. Cliente consulta catálogo.
2. Agrega items al carrito.
3. Confirma pedido y pago (simulado).
4. El backend valida mesa y disponibilidad.
5. Calcula total.
6. Crea pedido con estado `RECIBIDO`.
7. Publica evento `PedidoConfirmado` (simulado por consola).
8. Marca mesa como `OCUPADA`.

## Configuración rápida

1. Carga tus SPs en Supabase usando `backend/docs/supabase-stored-procedures.sql`.
2. Actualiza la cadena `Supabase:ConnectionString` en `backend/Restaurant.Api/appsettings.json`.
3. Ejecuta API:
   - `cd backend`
   - `dotnet run --project Restaurant.Api`
4. Ejecuta front:
   - `cd frontend`
   - `dotnet run --project Restaurant.Frontend`
5. Abre `http://localhost:5263`.
