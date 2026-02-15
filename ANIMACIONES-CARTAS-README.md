# Sistema de Animaciones 3D de Cartas - NBA Card Game

## 🎨 Resumen de Implementación

Se ha implementado un sistema completo de animaciones 3D realistas con efectos de física para el reparto de cartas utilizando la imagen `cartas.png`.

## 📁 Archivos Creados/Modificados

### Nuevos Archivos

1. **`wwwroot/css/card-animations.css`**
   - Sistema completo de animaciones CSS 3D
   - Perspectiva 3D y transformaciones
   - Animaciones de reparto con física realista
   - Efectos de partículas y trails
   - Animaciones de barajado y materialización

2. **`Components/Shared/CardDeck.razor`**
   - Componente visual del mazo de cartas
   - Usa la imagen `cartas.png` para el reverso
   - Efecto de cartas apiladas (5 niveles máximo)
   - Contador animado de cartas restantes
   - Estados: barajando, materializando, activo

3. **`Components/Shared/CardDealingAnimation.razor`**
   - Sistema de animación de reparto de cartas
   - Maneja cartas volando hacia jugadores
   - Efectos de partículas durante el vuelo
   - Zonas de jugadores con indicadores visuales
   - Soporta 2-4 jugadores con posiciones dinámicas

### Archivos Modificados

4. **`Features/Game/Game.razor`**
   - Integración del CSS de animaciones
   - Escena 3D del juego con perspectiva
   - Referencias a componentes de animación
   - Lógica de disparo de animaciones
   - Callbacks de completado

## 🎯 Características Implementadas

### 1. Mazo Central 3D
- ✅ Mazo visible en el centro de la pantalla
- ✅ Efecto de cartas apiladas con profundidad
- ✅ Contador circular con badge animado
- ✅ Hover effect (levanta 10px con rotación)
- ✅ Animación de materialización al inicio
- ✅ Efecto de brillo cuando está activo

### 2. Animaciones de Reparto
- ✅ Cartas vuelan desde el mazo hacia jugadores
- ✅ Trayectorias parabólicas con rotación 3D
- ✅ Easing con física realista
- ✅ Delays escalonados entre cartas
- ✅ Soporta múltiples rondas de reparto

### 3. Efectos Visuales
- ✅ Partículas que siguen la trayectoria de las cartas
- ✅ Sombras dinámicas con múltiples capas
- ✅ Animación de barajado del mazo
- ✅ Flip 3D al cambiar carta
- ✅ Glow effect en cartas importantes

### 4. Zonas de Jugadores
- ✅ Indicadores visuales de posición (top/right/bottom/left)
- ✅ Bordes punteados que se activan en turno del jugador
- ✅ Escala responsive (2-4 jugadores)
- ✅ Transiciones suaves

### 5. Animaciones Especiales
- ✅ Robo de cartas (swap animation)
- ✅ Carta de victoria (float + glow dorado)
- ✅ Indicadores de fase con aparición animada
- ✅ Zoom effect al robar carta del mazo

## 🎬 Flujo de Animaciones

### Al Iniciar el Juego
1. El mazo se materializa en el centro (1.2s)
2. Después de 1.2s, comienza el reparto inicial
3. Cada carta vuela hacia su jugador (0.8s por carta)
4. Delay de 300ms entre cada carta

### Al Cambiar Carta
1. Se activa el efecto de barajado del mazo (0.8s)
2. Se dispara la animación de una carta volando al jugador actual
3. La carta del jugador hace flip 3D
4. Se emiten partículas durante el vuelo

### Al Robar Carta Final
1. Animación similar al cambio de carta
2. La carta vuela específicamente al último jugador
3. Efecto de zoom al completarse

## 🎨 Variables CSS Personalizables

```css
:root {
    --card-width: 180px;           /* Ancho de carta */
    --card-height: 260px;          /* Alto de carta */
    --deck-perspective: 1200px;    /* Profundidad 3D */
    --animation-duration: 0.8s;    /* Duración del vuelo */
    --physics-easing: cubic-bezier(0.25, 0.46, 0.45, 0.94); /* Curva física */
}
```

## 📱 Responsive Design

- En pantallas < 768px:
  - Cartas se reducen a 120x180px
  - Contador se reduce a 40x40px
  - Fuente del contador a 1rem

## 🔧 Uso del Sistema

### Disparar Animación de Reparto Inicial
```csharp
await dealingAnimation.StartDealingAnimation(1); // 1 carta por jugador
```

### Disparar Carta Individual
```csharp
await dealingAnimation.DealSingleCard(playerIndex);
```

### Activar Barajado
```csharp
isShuffling = true;
await Task.Delay(800);
isShuffling = false;
```

## 🎯 Posiciones de Jugadores

- **2 jugadores**: Bottom (0), Top (1)
- **3 jugadores**: Bottom (0), Top (1), Right (2)
- **4+ jugadores**: Top (0), Right (1), Bottom (2), Left (3)

## ⚡ Performance

- Usa `transform` y `opacity` (GPU accelerated)
- `will-change` implícito en animaciones
- `backface-visibility: hidden` para mejor rendimiento
- Partículas limitadas a 5 por carta
- Animaciones con `forwards` para evitar reflows

## 🎨 Mejoras Futuras Opcionales

- [ ] Sonidos de cartas al repartir
- [ ] Vibración en móvil al recibir carta
- [ ] Trail más elaborado con canvas
- [ ] Animación de victoria más elaborada
- [ ] Modo oscuro alternativo
- [ ] Personalización de colores del mazo

## 🐛 Notas de Debugging

- Si las animaciones no se ven, verificar que el CSS esté cargado
- El componente requiere `@ref` para funcionar programáticamente
- Los delays son acumulativos (300ms * número de jugador)
- La perspectiva se aplica desde el contenedor `.card-game-scene`

## 📦 Dependencias

- Blazor Server (InteractiveServer)
- Bootstrap 5+ (para layout general)
- Imagen: `/Resources/cartas.png`

---

**Implementado por:** UX Designer Agent (Sally) 🎨
**Fecha:** 15 de febrero de 2026
**Estilo:** Animaciones 3D realistas con física
