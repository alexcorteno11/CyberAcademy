# Cyber Academy

Juego educativo de ciberseguridad en 2D, hecho en **C#** con **Unity**, para enseñar a pequeñas empresas (PyMEs) a reconocer y defenderse de los ataques informáticos más comunes. El jugador recorre una oficina en pixel art, atiende los equipos que están siendo atacados y toma decisiones reales para proteger el sistema.

Proyecto final de la materia de Programación Orientada a Objetos, Universidad Tecnológica de México (UNITEC).

| Oficina                      | Nivel 1: Phishing         | Nivel 2: Fuerza bruta     |
| ---------------------------- | ------------------------- | ------------------------- |
| ![Oficina](docs/oficina.png) | ![Nivel 1](docs/nvl1.png) | ![Nivel 2](docs/nvl2.png) |

| Nivel 3: Malware          | Nivel 4: Ransomware       | Campaña completada                         |
| ------------------------- | ------------------------- | ------------------------------------------ |
| ![Nivel 3](docs/nvl3.png) | ![Nivel 4](docs/nvl4.png) | ![Campaña completada](docs/completado.png) |

## Cómo se juega

1. El juego empieza en una **oficina** vista desde arriba. Un panel de objetivo indica qué equipo necesita atención.
2. Camina hasta el equipo marcado con la flecha y pulsa **E** para sentarte.
3. Se abre un **escritorio simulado** (estilo sistema operativo) con una aplicación por nivel. Abre la que corresponde y defiende el sistema.
4. Al superar el nivel vuelves a la oficina y se desbloquea el siguiente equipo. Si pierdes, puedes **reintentar**.
5. Al completar los cuatro niveles, termina la campaña.

**Controles:** movimiento con las teclas de dirección o WASD, **E** para interactuar con un equipo, **Esc** para salir del escritorio, y el mouse dentro de cada nivel.

## Niveles

| Nivel | Amenaza      | Aplicación    | Qué hace el jugador                                                                                                                                         | Autor                |
| ----- | ------------ | ------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------- |
| 1     | Phishing     | Correo        | Clasifica correos como legítimos o fraudulentos; sus aciertos y errores afectan la vida del sistema.                                                        | [Alejandro Corteño]  |
| 2     | Fuerza bruta | Configuración | Protege tres cuentas eligiendo contraseñas y el máximo de intentos fallidos del firewall; el juego simula el ataque sin guardar ni mostrar las contraseñas. | [Cristian Montañez]  |
| 3     | Malware      | Navegador     | Revisa la fuente y las pistas de cada descarga, decide si aceptarla o rechazarla y cuándo escanear con el antivirus.                                        | [Kevin Rosas]        |
| 4     | Ransomware   | Archivos      | Por turnos y con puntos de acción, respalda los archivos más importantes antes y durante el ataque, y restaura los que se cifran.                           | [Cuauhtemoc Sanchez] |

La oficina (menú principal), el escritorio genérico, la campaña y la integración final fueron desarrollados por Manuel Alejandro Corteño Jiménez.

## Arquitectura

El proyecto separa las reglas del juego de lo que se ve en pantalla:

- **Dominio** (`CyberAcademy.Dominio`): C# puro, sin dependencias de Unity. Contiene los niveles, los ataques, las defensas, el sistema simulado y la campaña.
- **Interfaz** (`CyberAcademy.UI` y `CyberAcademy.Hub`): scripts de Unity que dibujan el dominio, capturan las acciones del jugador y controlan la oficina.

Esta separación permite probar las reglas sin abrir Unity y cambiar la interfaz sin tocar la lógica.

### Conceptos de POO aplicados

- **Abstracción y polimorfismo mediante interfaces:** `IDefensa` (con su costo), `IAtaquePorPasos` e `ILimitadorDeIntentos`. `Nivel` trabaja con los contratos y no con los tipos concretos, así que agregar un ataque o una defensa no obliga a modificar `Nivel`.
- **Herencia:** `ControladorNivelBase` reúne lo común de los niveles (iniciar, terminar, reintentar) y cada `ControladorNivelN` agrega lo propio de su interfaz.
- **Patrón Factory:** las clases `CreadorDeNivel1` a `CreadorDeNivel4` y `CreadorDeCampana` construyen los niveles y la campaña.
- **Patrón Observer:** eventos de C# como `NivelTerminado`, `ReintentoSolicitado`, `Cerrado` e `InteraccionSolicitada` comunican la interfaz con el escritorio y el hub sin acoplarlos.
- **Campaña con recetas:** `Campana` guarda una lista de `Func<Nivel>`, de modo que cada intento construye un nivel nuevo y limpio.

### Estructura de carpetas

```
Assets/
├── Arte/Oficina/            # arte pixel art de la oficina
├── Prefabs/
│   ├── Apps/                # ventanas de las aplicaciones de cada nivel
│   └── ...                  # escritorios, íconos y botones reutilizables
├── Scenes/
│   ├── Oficina.unity        # escena principal (hub + escritorio)
│   ├── Escritorio.unity     # escena inicial del escritorio, ya integrada en Oficina
│   └── Sandbox/             # escenas para probar los niveles 3 y 4 por separado
└── Scripts/
    ├── Dominio/             # reglas del juego, sin dependencias de Unity
    │   ├── Ataques/         # Ataque (clase base), Phishing, FuerzaBruta, Malware, Ransomware,
    │   │                    # IAtaquePorPasos, ResultadoAtaque, TipoAtaque
    │   ├── Defensas/        # IDefensa, ILimitadorDeIntentos, Firewall, Antivirus
    │   ├── Juego/           # Nivel, Campana, CreadorDeNivel1..4, CreadorDeCampana,
    │   │                    # AccionesTurno, FaseNivel
    │   └── Sistema/         # SistemaSimulado, Correo, Archivo, Descarga y sus decisiones
    ├── Hub/                 # movimiento del jugador, computadoras, controlador de la oficina
    └── UI/                  # escritorio, ControladorNivelBase, controladores y paneles de cada nivel
```

Los scripts `Sandbox*` y `Pruebadenivel3` de la carpeta `UI` son herramientas de desarrollo que permitieron probar cada nivel de forma aislada; no forman parte del juego final.

## Cómo abrir el proyecto

**Requisitos:** Unity 6 (el proyecto se desarrolló con Unity 6000.6.7f1) y un editor de C# como Visual Studio.

1. Clona el repositorio:
   ```bash
   git clone https://github.com/alexcorteno11/CyberAcademy
   ```
2. Abre la carpeta desde Unity Hub y espera a que importe los archivos.
3. Abre la escena `Assets/Scenes/Oficina.unity` y pulsa **Play**.

También puedes descargar el ejecutable para Windows desde la sección **Releases** del repositorio, sin necesidad de abrir Unity. Si Windows muestra el error "Path too long" al extraerlo, descomprímelo en una ruta corta, por ejemplo `C:\CA`.

## Mejoras pendientes

- Rejugar niveles ya superados desde la oficina.
- Un quinto nivel final con un ataque combinado, donde el jugador reparte un presupuesto fijo entre capacitación, firewall, antivirus y respaldo.
- Sustituir la condición específica del nivel 2 en `EscritorioUI` por una propiedad común en `ControladorNivelBase`.
- Pruebas automáticas con un framework en lugar de pruebas manuales.
- Menú de pausa, música y pulido visual.

## Equipo

- Manuel Alejandro Corteño Jiménez
- Cristian Said Montañez Escamilla
- Kevin Rosas Galvan
- Cuauhtemoc Sanchez Ayala

## Créditos

- Arte de la oficina: pack **Office Pixel Art** de Imersa Studios (versión gratuita). Consulta la licencia del autor antes de redistribuir los archivos.

## Licencia

Proyecto académico.
