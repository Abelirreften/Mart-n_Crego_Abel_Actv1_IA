# Esquema de Steering Behaviors y Arquitectura del Proyecto


## 1. Ciclo de vida de cada agente (cada frame)

Todos los agentes (**Civilian**, **Criminal**, **Police**) comparten exactamente el mismo motor: **`Sight`** detecta el entorno y **`SteeringMachine`** combina los comportamientos activos.

```mermaid
flowchart LR
    A["Sight (Percepción)"] -->|"Lista de agentes visibles"| B["BaseBehaviour (Comportamientos)"]
    B -->|"Dirección * Peso"| C["SteeringMachine (Suma y suavizado)"]
    C -->|"Mover posición"| D["ResolveObstacleCollisions"]
    D -->|"Empuje si toca pared"| E["Posición final segura"]
```

### Paso a paso dentro de `SteeringMachine.Update()`
1. **Recopilar fuerzas:** Pregunta a cada comportamiento hijo (`Execute`) por su dirección deseada (`desiredDirection`) y su fuerza (`weight * weightMultiplier`).
2. **Sumar y limitar:** Suma todas las direcciones ponderadas y limita la magnitud máxima a `1.0`. Si el único comportamiento activo es `Arrive` cerca de la meta (`weight < 1`), el agente frena suavemente.
3. **Suavizar (`Lerp`):** Interpola la `Velocity` actual hacia la velocidad deseada para evitar giros bruscos o temblores (*jitter*).
4. **Resolución física:** Comprueba con `Physics.OverlapSphere` + `Physics.ComputePenetration` si la cápsula toca una pared u obstáculo móvil y la empuja fuera para que nunca atraviese objetos.


## 2. Qué hace cada Steering Behavior

```mermaid
flowchart TD
    subgraph Atracción["Comportamientos de Atracción"]
        S["Seek: Apunta directo a la posición actual del objetivo"]
        P["Pursuit: Predice dónde estará el objetivo usando su Velocity"]
        AR["Arrive: Igual que Seek, pero reduce el peso al entrar en slowingRadius"]
    end

    subgraph Repulsión["Comportamientos de Evasión y Obstáculos"]
        E1["Evade sin predicción (Separación): Empuja hacia fuera si otro agente está muy cerca"]
        E2["Evade con predicción: Huye de la posición futura del perseguidor"]
        OA["ObstacleAvoidance: 3 rayos frontales + repulsión 360° + deslizamiento tangencial"]
    end
```


> **¿Por qué `ObstacleAvoidance` añade un deslizamiento tangencial?**
> Si un agente choca de frente contra una caja plana, la fuerza de `Arrive` empuja hacia la derecha y la normal de la pared hacia la izquierda, anulándose entre sí. Al sumar una componente perpendicular a la normal (tangente), el agente rodea la pared en lugar de quedarse atascado.  



## 3. Combinación de comportamientos por tipo de agente

```mermaid
flowchart LR
    subgraph Civilian["Civil (Verde-Amarillo | Vel: 4.5)"]
        C1["Arrive hacia Puerta (1.1)"]
        C2["Separación de Civiles (1.0)"]
        C3["Evade predictivo de Criminales (2.1)"]
        C4["ObstacleAvoidance (2.6)"]
    end

    subgraph Criminal["Criminal (Rojo-Naranja | Vel: 4.8)"]
        R1["Seek a Civil cercano (0.5)"]
        R2["Pursuit predictivo a Civil (1.2)"]
        R3["Separación de Criminales (0.9)"]
        R4["Evade predictivo de Policías (1.6)"]
        R5["ObstacleAvoidance (2.6)"]
    end

    subgraph Police["Policía (Azul-Morado | Vel: 5.3)"]
        P1["Seek a Criminal cercano (0.4)"]
        P2["Pursuit predictivo a Criminal (1.2)"]
        P3["Arrive al Criminal cercano (1.1)"]
        P4["Separación de Policías (0.9)"]
        P5["ObstacleAvoidance (2.6)"]
    end
```

### Reglas de prioridad (por qué los pesos tienen esos valores)
- **`ObstacleAvoidance` (2.6)** es siempre el peso más alto para que ningún agente sacrifique la evitación de muros por perseguir o huir.
- **`Evade` ante amenazas (2.1 / 1.6)** supera a `Arrive` (1.1) y `Pursuit` (1.2): si un criminal aparece delante de un civil, el instinto de supervivencia prevalece sobre ir recto a la puerta.
- **Separación (~0.9–1.0)** es moderada para mantener distancia personal sin dispersar demasiado al grupo.


## 4. Mapa de scripts del proyecto

| Script | Responsabilidad única |
| --- | --- |
| `SteeringMachine.cs` | Suma todos los comportamientos, suaviza la velocidad, rota la cápsula y evita atravesar colliders. |
| `BaseBehaviour.cs` | Clase base común con `weightMultiplier` y referencia a `Sight`. |
| `Sight.cs` | Detecta otros `IVisible` dentro de `radius` mediante `Physics.OverlapSphere`. |
| `IVisible.cs` | Interfaz común para identificar rol (`IsCivilian`, `IsCriminal`, `IsPolice`) y leer `Velocity`. |
| `SeekBehaviour.cs` | Dirección lineal hacia el objetivo visible más cercano. |
| `PursuitBehaviour.cs` | Dirección predictiva hacia la posición futura del objetivo. |
| `ArriveBehaviour.cs` | Acercamiento con desaceleración progresiva dentro de `slowingRadius`. |
| `EvadeBehaviour.cs` | Repulsión cercana (separación) o evasión predictiva ante amenazas. |
| `ObstacleAvoidanceBehaviour.cs` | 3 *whiskers* frontales, margen 360° y rodeo tangencial de obstáculos. |
| `Civilian.cs` / `Criminal.cs` / `Police.cs` | Identidad del agente y acciones al entrar en rango (evacuar, capturar, detener). |
| `ExitZone.cs` | Respaldo en la puerta blanca para evacuar a los civiles que llegan. |
| `MovingObstacle.cs` | Oscila barreras en el Nivel 3 para crear un entorno dinámico. |
| `SimulationManager.cs` / `SimulationUI.cs` | Cambio entre los 3 niveles, ajuste de cantidades, reinicio y contadores en pantalla. |
