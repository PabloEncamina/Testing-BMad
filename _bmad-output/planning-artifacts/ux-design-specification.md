---
stepsCompleted: ["step-01-init", "step-02-discovery", "step-03-core-experience", "step-04-emotional-response"]
inputDocuments: 
  - "_bmad-output/planning-artifacts/prd.md"
  - "_bmad-output/planning-artifacts/prd-validation-report.md"
  - "_bmad-output/planning-artifacts/project-context.md"
workflowType: 'ux-design'
projectName: 'Testing BMad'
elicitationMethods: ["User Persona Focus Group", "What If Scenarios"]
---

# UX Design Specification - Testing BMad

**Author:** Oh Gran Maestro
**Date:** 2026-01-13

---

## Executive Summary

### Project Vision

**Testing BMad** es una herramienta de **entretenimiento interactivo** diseñada para content creators que produce contenido viral capturando **reacciones genuinas** en juegos de bluffing con cartas NBA. El espectador de YouTube ve todas las cartas desde el principio (como un observador omnisciente), pero los jugadores NO - creando el drama perfecto cuando descubren que fueron engañados.

El objetivo: Capturar momentos "clip-worthy" donde las reacciones auténticas vienen del engaño revelado - el espectador ya SABÍA que Javi tenía a Ben Simmons, pero VER la cara de Miguel cuando descubre que robó basura es el contenido dorado.

### Target Users

**Primary: Content Creators (Miguel/Drafteados)**
- Graban contenido para YouTube (audiencia verá video después)
- **INSIGHT CLAVE:** Espectadores de YouTube ven el video SABIENDO el resultado - disfrutan las reacciones
- Necesitan capturar reacciones genuinas de jugadores que NO saben qué cartas tienen los demás
- Vista espectador debe mostrar TODO para OBS (información completa = mejor contenido)
- Jugadores deben poder esconder sus cartas entre ellos durante la grabación
- Control del reveal para asegurar captura de las mejores reacciones

**Secondary: Invited Players (Javi)**
- Juegan desde dispositivos móviles (principalmente iOS)
- Pueden estar en remoto O en la misma sala que el creator
- **CRÍTICO:** No deben ver las cartas de otros jugadores durante el juego (sorpresa genuina)
- **CRÍTICO:** Su propia carta debe estar protegida de miradas físicas si están en persona
- Motivación: Ganar el "pique", engañar exitosamente, reaccionar auténticamente
- El bluffing funciona porque NO saben qué tienen los demás (solo sus gestos/decisiones)

**Tertiary: Stream Viewers (Laura)**
- Audiencia pasiva que mira videos grabados en YouTube
- **VEN TODO DESDE EL PRINCIPIO:** Vista espectador muestra todas las cartas
- Disfrutan viendo a jugadores engañarse sin saber la verdad
- Anticipan el momento del reveal: "Miguel va a robar y va a descubrir que es basura"
- Satisfacción viene de ver reacciones genuinas cuando la verdad sale a la luz
- La tensión es: "¿Cuándo se darán cuenta?"

### Key Design Challenges

**1. Asimetría de Información - Jugador vs Espectador**
- **Espectadores (YouTube):** Ven TODAS las cartas desde fase 1 (vista omnisciente)
- **Jugadores:** Solo ven su propia carta, NO las de otros (sorpresa genuina)
- **Challenge:** UI del jugador debe esconder información incluso en persona (mobile privacy)
- **Beneficio:** Espectadores disfrutan viendo a jugadores tomar decisiones "malas" sin saberlo
- **Ejemplo:** Laura ve que Javi tiene a Simmons (basura), Miguel cree que es buena y la roba → reacción genuina

**2. Mobile Privacy para Bluffing En Persona**
- Jugadores pueden estar en la misma sala física durante grabación
- Carta debe estar oculta por defecto en pantalla mobile (no accidental reveal en cámara)
- Tap-hold para ver en privado con haptic feedback
- Protección contra "miradas" de otros jugadores en la mesa

**3. Control del Reveal para Captura de Reacciones**
- Content creator necesita pausar antes del reveal final
- Asegurar que está grabando las reacciones de todos los jugadores
- Reveal dramático por fases con animación
- Momento pausable donde el creator dice "¡Atención, se viene el reveal!"

**4. Overlay OBS - Información Completa Siempre Visible**
- Vista espectador muestra TODAS las cartas desde el inicio
- Layout compacto que no tapa las cámaras de los jugadores
- Actualización en tiempo real de cambios de cartas y robos
- Stats destacadas para que espectador entienda quién va ganando ANTES que los jugadores

**5. Bluffing Basado en Decisiones, No en Información**
- Jugadores hacen bluffing con gestos, confianza verbal, timing de decisiones
- NO tienen información perfecta (solo ven su carta)
- Pueden inferir de las decisiones de otros ("¿por qué cambió 3 veces?")
- Sistema opcional de "gestos de confianza" para vender la carta

### Design Opportunities

**1. Vista Omnisciente para Espectadores**
- Overlay de OBS muestra TODAS las cartas con stats destacadas
- Espectadores pueden calcular mentalmente quién va ganando
- Indicadores visuales: "Miguel está por robar una carta de 12 PPG" (malo)
- Crear anticipación: espectador SABE que viene una mala decisión
- **Beneficio:** Espectadores se sienten "más listos" que los jugadores, engagement aumenta

**2. UI de Privacy Extrema para Jugadores**
- Carta oculta por defecto con blur + "Tap-hold para ver"
- Haptic feedback al revelar solo al jugador
- Ángulo de visión limitado (privacy screen effect en CSS)
- Protección contra shoulder surfing en grabaciones en persona
- **Beneficio:** Reacciones genuinas porque nadie sabe nada excepto espectadores

**3. Reveal Cinematográfico con Control**
- **Pre-Reveal:** Creator presiona "Preparar Reveal" → todos los jugadores ven "Reveal en 3... 2... 1..."
- **Reveal Progresivo:** Animación que revela cartas por ranking (último → primero)
- **Opción Skip:** Botón "Skip to Results" para replays rápidos
- **Post-Reveal:** Destacar el "peor robo" o "mejor engaño" con replay
- Creator tiene control total del timing
- **Beneficio:** Maximiza captura de reacciones auténticas

**4. Tensión Asimétrica - Espectador Sabe, Jugador No**
- Espectadores ven stats en tiempo real, jugadores solo intuyen
- Vista espectador puede mostrar "probabilidad de ganar" calculada (Phase 2)
- Resaltar decisiones "malas" antes de que el jugador las haga (Phase 2)
- **Ejemplo:** Javi está por cambiar Jordan (30 PPG) → Vista espectador: "⚠️ Mala decisión"
- **Beneficio:** Espectadores anticipan drama, aumenta engagement

**5. Safety en Decisiones Críticas**
- **Confirmación solo para Steal:** "¿Seguro que quieres robar la carta de [Jugador]?"
- **Tap-hold para ver carta:** Previene reveals accidentales en cámara
- **NO undo general:** Decisiones permanentes mantienen tensión
- **Beneficio:** Previene errores críticos sin ralentizar el juego

**6. Sistema Opcional de Gestos de Confianza**
- Jugadores pueden enviar señales visuales: "Confiado 😎", "Nervioso 😰", "Pensando 🤔"
- Completamente opcional (no requerido para jugar)
- Pueden ser verdad o mentira (parte del bluffing)
- **Beneficio:** Bluffing digital para jugadores remotos, contenido visual para espectadores

**7. Overlay OBS Progresivo (MVP → Phase 2)**
- **MVP:** Overlay estático con todas las cartas visibles
- **Phase 2:** Predicciones de probabilidad, highlights automáticos de momentos dramáticos
- **Phase 2:** Marcadores de timestamps para edición rápida
- **Beneficio:** Start simple, evoluciona con feedback de content creators

---

## Core User Experience

### Defining Experience

**The Core Loop:**
El corazón de Testing BMad es el **ciclo de decisión bajo incertidumbre**: Ver tu carta → Decidir si cambiar o mantener → Observar decisiones de rivales → Inferir sus cartas → Ejecutar el robo → Descubrir la verdad en el reveal.

La acción más frecuente y crítica es **"¿Cambio mi carta o la mantengo?"** - esta decisión se repite hasta 3 veces por jugador y define si tomas riesgos o juegas seguro. Si esta interacción es clara, rápida, y genera tensión, todo lo demás fluye.

**The Experience Promise:**
- **Para Jugadores:** Sorpresa genuina + decisiones con consecuencias + drama revelado
- **Para Creators:** Reacciones auténticas capturadas + control del climax + contenido viral automático
- **Para Espectadores:** Omnisciencia dramática + anticipar errores + disfrutar reacciones

### Platform Strategy

**Responsive-First Design:**
Testing BMad funciona en **cualquier dispositivo** - la experiencia se adapta al contexto de uso:

**Mobile (iOS/Android):**
- Vista de jugador optimizada para touch y privacidad
- Tap-hold para revelar carta solo al jugador
- Orientación vertical (portrait) preferida
- Haptic feedback para confirmaciones
- Safe areas respetadas (notch, barras)

**Desktop (Chrome/Edge/Safari):**
- Vista de jugador con mouse/keyboard
- Vista espectador optimizada para OBS overlay
- Click-hold o hover para revelar carta
- Layout horizontal aprovechando espacio

**Tablet (iPad):**
- Híbrido: touch + espacio visual
- Funciona tanto para jugadores como para vista espectador
- Orientación landscape recomendada

**Technical Foundation:**
- Blazor Server con SignalR (sincronización en tiempo real)
- CSS responsive con breakpoints adaptables
- Una sola UI que escala, no múltiples apps

### Effortless Interactions

Estas interacciones deben ser **cero fricción** - los usuarios ni siquiera piensan en ellas:

**1. Stat Activo - Siempre Visible:**
- El stat que se está midiendo (PPG, RPG, etc.) debe ser **EL elemento visual más prominente**
- Visible en ambas vistas: jugador Y espectador
- Tamaño grande, color destacado, posición fija
- No debe haber duda: "Estamos midiendo PUNTOS POR JUEGO"

**2. Turn Order - Claridad Total:**
- **Turno actual:** "Ahora juega: [Javi]" con indicador visual (pulso, highlight)
- **Próximo turno:** "Siguiente: [Miguel]" visible para anticipación
- **Contexto de fase:** "Phase 1: Changes (Turno 2/3 de cambios)"
- Visible para jugadores Y espectadores simultáneamente

**3. Ranking en Tiempo Real (Vista Espectador):**
- La carta ganadora destacada con **borde dorado** o **icono de corona**
- Actualización dinámica cuando alguien cambia carta y toma liderato
- Un vistazo = sabes quién va ganando en cualquier fase
- Stats comparativos visibles (30 PPG vs 25 PPG vs 18 PPG)

**4. Ver Carta en Privado:**
- Default: Carta oculta (blur + icono de ojo)
- Tap-hold (mobile) o Click-hold (desktop) para revelar
- Haptic feedback al revelar (mobile)
- Protección contra shoulder surfing y cámara

**5. Unirse a Sala - Sub-30 Segundos:**
- WhatsApp → Click link → Enter código (NBA-XXXX) → Jugar
- Sin registro, sin formularios largos
- Auto-focus en campo de código
- Validación instantánea

**6. Cambios Restantes - Siempre Visible:**
- Indicador claro: "Cambios restantes: 2/3"
- Color coding: 3 = verde, 2 = amarillo, 1 = naranja, 0 = gris
- Jugador nunca pregunta "¿puedo cambiar otra vez?"

**7. Transiciones de Fase - Sin Confusión:**
- Notificación clara: "Phase 1 completada → Iniciando Phase 2: Steal"
- Explicación breve de nuevas reglas si es primera vez
- Indicador visual del progreso del juego

### Critical Success Moments

Los momentos **make-or-break** que determinan si el juego funciona:

**1. Primer Turno del Jugador Novato (30 segundos):**
- **Momento:** Javi ve su primera carta (Kobe - 25 PPG)
- **Success:** Sin preguntar, entiende que puede cambiar o mantener
- **Cómo:** UI muestra stat activo prominente + botones claros "Cambiar Carta" / "Mantener Esta"
- **Feedback:** Si cambia, nueva carta aparece con animación + stat actualizado
- **Fail:** Si pregunta "¿qué hago ahora?", la UI falló

**2. Decisión del Robo - Intencionalidad Total:**
- **Momento:** Miguel decide robar la carta de Javi en Phase 2
- **Success:** Sabe exactamente a quién le roba y lo confirma conscientemente
- **Cómo:** UI muestra "¿Robar carta de [Javi]?" con confirmación obligatoria
- **Contexto:** Miguel ve que Javi cambió 3 veces → infiere que tiene buena carta
- **Fail:** Si roba por error o sin saber a quién, la UI falló

**3. Reveal Final - Claridad Absoluta:**
- **Momento:** Reveal muestra todas las cartas simultáneamente
- **Success:** Todos ven inmediatamente quién ganó y quién perdió
- **Cómo:** Animación progresiva por ranking (último → primero) + stats comparativos
- **Highlight:** "Peor Robo: Miguel robó Simmons (15 PPG)" o "Mejor Carta: Javi con Jordan (30 PPG)"
- **Fail:** Si hay confusión sobre el resultado, la UI falló

**4. "¡OTRA!" - Replay Inmediato:**
- **Momento:** Javi termina la ronda y quiere venganza
- **Success:** Botón "Play Again" visible y accesible
- **Cómo:** Post-reveal, botón prominente mantiene a todos los jugadores actuales
- **Setup rápido:** Nuevas cartas, mismo stat o permitir cambiar stat
- **Fail:** Si toma >30 segundos empezar nueva ronda, momentum se pierde

**5. Vista Espectador en OBS - Broadcast-Ready:**
- **Momento:** Miguel abre /spectate/NBA-XXXX en OBS
- **Success:** Vista se integra perfectamente sin ajustes manuales
- **Cómo:** Aspect ratio fijo 16:9, layout compacto, info completa visible
- **Overlay:** Todas las cartas visibles desde Phase 1 + stat activo + turn order + ranking
- **Fail:** Si ocupa demasiado espacio o no es clara en stream, la UI falló

### Experience Principles

Principios guía para **todas** las decisiones de UX:

**1. Asimetría de Información es la Feature:**
- Espectadores ven TODO, jugadores ven SOLO su carta
- La UI debe proteger esta asimetría agresivamente
- Diseño de privacidad > diseño de usabilidad (cuando hay conflicto)
- Reacciones genuinas dependen de sorpresa genuina

**2. Stat Activo es el Norte Visual:**
- En toda vista, en toda fase, el stat activo debe ser obvio
- Jerarquía visual: Stat Activo > Turn Order > Ranking > Todo lo demás
- Si un jugador pregunta "¿qué estamos midiendo?", fallamos

**3. Turn Order Siempre Claro:**
- Nunca debe haber confusión sobre quién juega ahora
- Anticipación: mostrar quién sigue reduce ansiedad
- Indicadores visuales redundantes (color + texto + animación)

**4. Ranking en Tiempo Real para Espectadores:**
- Vista espectador debe responder "¿quién va ganando?" con un vistazo
- Actualización dinámica cuando cambia el liderato
- Espectadores deben sentirse "más listos" que jugadores

**5. One-Hand Mobile UX:**
- Jugadores pueden operar con una mano (especialmente en grabaciones)
- Botones grandes, accesibles en zona del pulgar
- Tap-hold funciona mejor que gestos complejos

**6. Confirmación Solo en Decisiones Críticas:**
- Steal = confirmación obligatoria (irreversible y dramático)
- Cambiar carta = NO confirmación (es reversible con cambios restantes)
- Balance: safety vs flow

**7. Responsive = Una UI, Múltiples Contextos:**
- No diseñamos 3 apps (mobile/tablet/desktop)
- Diseñamos 1 sistema que se adapta al contexto
- Mobile-first, escala hacia arriba

---

## Desired Emotional Response

### Primary Emotional Goals

**Para Jugadores:**

1. **Tensión Emocionante (No Ansiedad):**
   - Durante las decisiones: "¿Cambio o no?" genera tensión placentera
   - No estrés negativo - es un juego de piques, no de consecuencias reales
   - El azar del mazo es el "villano", no otros jugadores

2. **Sorpresa Genuina en el Reveal:**
   - El momento "¡¿QUÉ?! ¡¿TENÍA ESO?!" debe ser shock positivo
   - Reacciones auténticas capturadas (gritos, risas, incredulidad)
   - Reveal es entretenimiento, no humillación

3. **Attribution Balance - Ganar/Perder:**
   - **Ganador:** Sensación de habilidad - "Elegí bien, leí a mis rivales"
   - **Perdedor:** Atribución a suerte - "Me tocaron malas cartas, mala suerte"
   - Crítico: Perdedor NO debe sentir vergüenza, debe querer revancha
   - Diseño de feedback que refuerza este balance psicológico

4. **Rivalidad Divertida (No Toxicidad):**
   - Competencia amistosa, no hostilidad
   - "Te voy a ganar la próxima" en lugar de resentimiento
   - El juego debe crear contenido/momentos, no conflictos reales

**Para Content Creators:**

1. **Confianza y Control:**
   - "Tengo el control del momento" durante la grabación
   - Poder pausar el reveal, asegurar que las cámaras están listas
   - Herramientas que no fallan en el momento crítico

2. **Satisfacción al Capturar el Momento:**
   - "Ese fue EL clip" cuando el reveal genera reacciones perfectas
   - Sensación de haber producido contenido valioso sin esfuerzo
   - La herramienta hace su trabajo invisible

**Para Espectadores:**

1. **Anticipación Omnisciente:**
   - "Miguel va a robar esa carta y es basura" - saber antes que los jugadores
   - Tensión dramática: "¿Cuándo se darán cuenta?"
   - Sentirse "más listo" que los jugadores crea engagement

2. **Satisfacción Vicaria:**
   - "¡Lo sabía! ¡Robó basura!" cuando se cumple la predicción
   - Disfrutar las reacciones genuinas sin estar en riesgo
   - Humor en ver errores ajenos sin maldad

### Emotional Journey Mapping

**Fase 1: Primer Contacto**
- **Emoción:** Curiosidad + Escepticismo ligero
- **Pensamiento:** "¿Qué es esto? ¿Será complicado?"
- **Diseño:** Setup debe ser tan simple que el escepticismo desaparezca en 30 segundos

**Fase 2: Primera Ronda - Aprendizaje**
- **Emoción:** Confusión inicial → Claridad rápida
- **Pensamiento:** "No entiendo... ah, ya lo pillé"
- **Diseño:** UI auto-explicativa, primer turno es tutorial invisible
- **Success Metric:** Jugador completa primer turno sin preguntar

**Fase 3: Durante el Juego - Core Loop**
- **Emoción:** Tensión creciente + Anticipación
- **Pensamiento:** "¿Mantengo esta carta o arriesgo?" / "¿Miguel tiene buena carta?"
- **Diseño:** Indicadores claros de fase, countdown para crear urgencia sin presión

**Fase 4: Phase 2 - Steal**
- **Emoción:** Decisión crítica + Lectura psicológica
- **Pensamiento:** "Javi cambió 3 veces, debe tener buena carta... ¡se la robo!"
- **Diseño:** Confirmación que hace la decisión consciente e intencional

**Fase 5: Pre-Reveal**
- **Emoción:** Tensión máxima + Anticipación del climax
- **Pensamiento:** "A ver quién ganó... espero haber elegido bien"
- **Diseño:** Pausa controlada por creator, build-up visual

**Fase 6: Reveal**
- **Emoción:** Shock + Sorpresa + Risa
- **Jugadores:** "¡¿QUÉ?! ¡¿TENÍAS ESO?!" (reacciones genuinas)
- **Espectadores:** "¡Lo sabía! ¡Robó basura!" (satisfacción de predicción)
- **Diseño:** Animación progresiva que maximiza drama

**Fase 7: Post-Reveal**
- **Ganador:** Celebración + Sensación de habilidad ("Elegí bien")
- **Perdedor:** Risa + Atribución a suerte ("Mala suerte con el mazo")
- **Todos:** Ganas de replay ("¡OTRA! Ahora te gano")
- **Diseño:** Confetti para ganador, feedback neutro para perdedor, botón "Play Again" prominente

**Fase 8: Nueva Partida**
- **Emoción:** Reset emocional completo + Venganza
- **Pensamiento:** "Esta vez va a ser diferente"
- **Diseño:** Setup rápido (<30 seg), sin handicaps ni ventajas del juego anterior

**Fase 9: Si Algo Sale Mal (Error/Bug)**
- **Emoción a EVITAR:** Frustración genuina, confusión sin salida
- **Emoción DESEADA:** Paciencia + Confianza en que se resolverá
- **Diseño:** Mensajes de error claros, reconexión automática, estado persistente

### Micro-Emotions

**Confianza vs Confusión:**
- **Goal:** Confianza constante en qué hacer ahora
- **Design:** Stat activo siempre visible, turn order claro, botones obvios
- **Avoid:** "¿Qué hago ahora?" o "¿Es mi turno?"

**Anticipación vs Ansiedad:**
- **Goal:** Anticipación placentera ("viene algo bueno")
- **Design:** Countdown visible pero no agresivo, transiciones suaves
- **Avoid:** Ansiedad por tiempo insuficiente o presión innecesaria

**Sorpresa vs Confusión:**
- **Goal:** Sorpresa clara en reveal ("¡No puede ser!")
- **Design:** Reveal progresivo con contexto (stats comparativos)
- **Avoid:** Confusión sobre quién ganó o por qué

**Satisfacción vs Frustración:**
- **Goal:** Satisfacción al completar acciones
- **Design:** Feedback inmediato (animaciones, confirmaciones)
- **Avoid:** Frustración por lag, bugs, o UI poco responsiva

**Diversión vs Vergüenza:**
- **Goal:** Perder debe ser divertido, no vergonzoso
- **Design:** Feedback que atribuye pérdida a azar, no a incompetencia
- **Avoid:** Destacar al "peor jugador" o decisiones "estúpidas"

**Rivalry vs Toxicity:**
- **Goal:** Competencia amistosa ("te voy a ganar")
- **Design:** Sin chat (evita insultos), gestos opcionales (no obligatorios)
- **Avoid:** Herramientas que permitan toxicidad o bullying

### Design Implications for Emotional Goals

**1. Attribution Balance - Ganar debe sentirse mérito, Perder debe sentirse azar:**

**UX Decisions:**
- **Reveal del Ganador:** Confetti digital + "¡Gran lectura de rivales!" o "¡Decisión inteligente!"
- **Reveal del Perdedor:** Neutral, sin destacar negativamente - "Esta ronda fue para [Ganador]"
- **Lenguaje:** Evitar "perdiste porque..." o "mala decisión"
- **Framing:** "El mazo no te favoreció" vs "Fallaste en tu estrategia"

**2. Omnisciencia para Espectadores - Anticipación sin Spoilers para Jugadores:**

**UX Decisions:**
- **Vista Espectador:** Todas las cartas visibles + emote cuando alguien hace downgrade
- **Emote Sutil:** 😬 o 📉 cuando jugador cambia Jordan por Simmons (solo espectadores lo ven)
- **No Intrusivo:** Emote pequeño, no distrae del contenido principal
- **Humor Visual:** Espectadores pueden reír anticipando el reveal

**3. Tensión Placentera - No Estrés Negativo:**

**UX Decisions:**
- **Countdown:** Visible pero generoso (15-20 segundos por decisión)
- **No Penalización:** Si tiempo expira, auto-mantiene carta actual (decisión conservadora)
- **Fase Indicators:** Siempre claro qué fase estamos, cuánto falta
- **Visual Calm:** Colores no agresivos, animaciones suaves

**4. Reveal Dramático - Climax Controlado:**

**UX Decisions:**
- **Botón "Preparar Reveal":** Creator controla el momento exacto
- **Animación Progresiva:** Último lugar → Primer lugar (build-up)
- **Stats Comparativos:** Mostrar diferencias (30 PPG vs 15 PPG)
- **Confetti Solo Ganador:** Celebración visual sin humillar perdedor

**5. Replay Inmediato - Mantener Momentum:**

**UX Decisions:**
- **Botón "Play Again":** Prominente post-reveal
- **Setup <30 segundos:** Nuevas cartas, mismo grupo, listo
- **Reset Total:** Sin ventajas, sin handicaps, partida limpia
- **Opción cambiar stat:** "¿Misma stat o cambiar?" (variedad)

### Emotional Design Principles

**1. Winner Feels Skill, Loser Feels Luck:**
- Todo feedback refuerza esta atribución psicológica
- Ganador: Lenguaje de habilidad ("gran lectura", "decisión inteligente")
- Perdedor: Lenguaje de azar ("mala suerte", "el mazo no favoreció")
- Nunca: "Perdiste porque tomaste malas decisiones"

**2. Spectators Feel Omniscient, Players Feel Surprised:**
- Vista espectador: Información completa + emotes de "downgrade"
- Vista jugador: Información limitada, sorpresa genuina en reveal
- Balance: Espectadores anticipan, jugadores descubren

**3. Anticipation Without Anxiety:**
- Tensión es placentera, no estresante
- Countdown visible pero generoso
- Decisiones tienen consecuencias pero no penalizaciones severas
- Azar es el "villano", no otros jugadores

**4. Immediate Feedback, Delayed Reveal:**
- Acciones (cambiar carta, robar) tienen feedback inmediato
- Resultado final (quién ganó) se revela dramáticamente al final
- Balance entre gratificación inmediata y suspense sostenido

**5. Celebration Without Humiliation:**
- Ganador celebrado con confetti y mensajes positivos
- Perdedor no destacado negativamente (sin "último lugar")
- Todos invitados a "Play Again" sin jerarquías

**6. Clean Slate Every Round:**
- Nueva partida = nuevo comienzo completo
- Sin handicaps, sin ventajas, sin memory de ronda anterior
- Cada ronda es independiente emocionalmente

---
