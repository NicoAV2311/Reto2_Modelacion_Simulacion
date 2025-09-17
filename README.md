# PacmanPRNG

Este proyecto es una implementación de un juego tipo Pac-Man en C# utilizando Windows Forms. El objetivo es recrear la experiencia clásica de Pac-Man, incluyendo un mapa similar al original, fantasmas con diferentes comportamientos y la recolección de puntos (pepitas).

## Características principales

- **Mapa estilo Pac-Man clásico:**
  - El tablero tiene paredes y caminos inspirados en el juego original.
  - Todas las áreas están conectadas para permitir el libre movimiento de Pac-Man.
- **Pepitas (puntos):**
  - Pac-Man puede recolectar pepitas distribuidas en todas las casillas libres del mapa.
  - Cada pepita suma puntos al puntaje total.
- **Fantasmas con IA variada:**
  - Fantasma aleatorio: se mueve de forma impredecible.
  - Fantasma perseguidor: sigue a Pac-Man.
  - Fantasma patrulla: se mueve horizontalmente.
  - Fantasma evasor: huye de Pac-Man.
- **Sistema de puntaje:**
  - El puntaje aumenta al recolectar pepitas.
  - El juego termina si Pac-Man es atrapado por un fantasma.

## Estructura del proyecto

- `Form1.cs`: Ventana principal, lógica del juego, renderizado, manejo de eventos y control de puntaje.
- `Player.cs`: Lógica de movimiento y renderizado de Pac-Man.
- `Ghost.cs`: Lógica de movimiento y renderizado de los fantasmas, incluyendo diferentes tipos de IA.
- `PRNG.cs`: Generador pseudoaleatorio personalizado para los movimientos aleatorios.
- `Program.cs`: Punto de entrada de la aplicación.
- `PacmanPRNG.csproj`: Archivo de proyecto para .NET 6.0 Windows Forms.

## Requisitos

- .NET 6.0 SDK o superior
- Windows (el proyecto utiliza Windows Forms)

## Instrucciones de ejecución

1. **Clona el repositorio:**
   ```powershell
   git clone https://github.com/NicoAV2311/Reto2_Modelacion_Simulacion.git
   cd "Reto2_Modelacion_Simulacion"
   ```
2. **Compila y ejecuta el proyecto:**
   ```powershell
   dotnet build
   dotnet run
   ```

## Controles del juego

- Usa las flechas del teclado para mover a Pac-Man (arriba, abajo, izquierda, derecha).
- El objetivo es recolectar todas las pepitas evitando a los fantasmas.

## Créditos y notas

- Proyecto realizado para la materia de Modelación y Simulación de Sistemas.
- Inspirado en el clásico Pac-Man.
- Puedes modificar el mapa, la cantidad y el comportamiento de los fantasmas editando los archivos fuente.

---

¡Disfruta el juego y siéntete libre de compartirlo o mejorarlo con tus compañeros!