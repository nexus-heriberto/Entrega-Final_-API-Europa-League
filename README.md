# ⚽ API de Gestión - EuropaLeagueAPI

Este proyecto consiste en una API robusta desarrollada en .NET Core para la gestión de torneos de fútbol. Implementa patrones de arquitectura limpia (Repositories y Services) e integra validaciones lógicas estrictas para garantizar la consistencia en el registro de equipos, jugadores, partidos y planillas oficiales.

---

## 🧪 Laboratorio de Pruebas y Validación (Auditoría en Swagger)

A continuación, se documenta el ciclo completo de pruebas de software, compuesto por **3 escenarios de éxito (Positivos)** y **2 escenarios de control de errores (Negativos)**.

### 🟢 CASOS POSITIVOS (Flujos de Éxito)

#### 1. Positivo 1: Registro de Jugador Titular
* **Endpoint:** `POST /api/Player`
* **Descripción:** Registro exitoso del jugador Andrés Andrade en el equipo asignado, forzando los parámetros clave en la raíz del JSON para asegurar la persistencia correcta en la base de datos.
* **Resultado:** Código **201 Created**.

#### 2. Positivo 2: Registro de Jugador Suplente (Control de Dorsal)
* **Endpoint:** `POST /api/Player`
* **Descripción:** Registro de Jefferson Duque en el mismo club. El sistema validó correctamente que el número de camiseta (`shirtNumber: 9`) no estuviera repetido en la plantilla del mismo equipo.
* **Resultado:** Código **201 Created**.

#### 3. Positivo 3: Registro de la Alineación Completa
* **Endpoint:** `POST /api/MatchLineups`
* **Descripción:** Vinculación oficial de los jugadores creados (IDs reales del sistema) dentro de la nómina de un partido existente, consolidando el acta del encuentro.
* **Resultado:** Código **200 OK / 201 Created**.

---

### 🔴 CASOS NEGATIVOS (Validaciones de Seguridad)

#### 4. Negativo 1: Control de Inexistencia de Entidades (Torneo Inválido)
* **Endpoint:** `POST /api/Match`
* **Descripción:** Intento deliberado de programar un partido asignándole un torneo inexistente en el sistema (`tournamentId: 999`).
* **Resultado:** Código **404 Not Found**. El sistema interceptó la anomalía y arrojó el mensaje controlado:  
  `"message": "No se encontró el torneo con ID 999"`

#### 5. Negativo 2: Control de Inexistencia de Entidades (Equipo Inválido)
* **Endpoint:** `POST /api/Match`
* **Descripción:** Intento de crear un partido asignándole un código de equipo local inexistente (`homeTeamId: 999`).
* **Resultado:** Código **404 Not Found**. El backend impidió registros huérfanos en la base de datos respondiendo de manera controlada:  
  `"message": "No se encontró el equipo con ID 999"`