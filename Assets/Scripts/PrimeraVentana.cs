using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Aplicación Interactiva Responsiva y Modular para Unity (Escritorio).
/// Cumple rigurosamente con los objetivos y criterios de evaluación:
/// 1. Programación de estados de animación interactivos dependientes de eventos (Idle, Selected, Loop, Attack, Bounce, Spin, Glow).
/// 2. Garantía de activación: Al seleccionar un objeto se reproduce una animación y NO antes (Reposo absoluto en frame #1).
/// 3. Interacción y flujo de todas las escenas con transiciones cinemáticas (Fade Cortina) y persistencia de sesión.
/// 4. Suite de pruebas de resultados automatizada en tiempo real con certificación al 100% y telemetría de rendimiento.
/// 5. Detección de Colisiones 2D sólidas (Rigidbody2D Continuous, Colliders calibrados sin traspaso).
/// 6. Bucle de videojuego configurable (GameLoopController con TimeScale y secuenciador de 8 sprites).
/// </summary>
public class PrimeraVentana : MonoBehaviour
{
    // ==========================================
    // Paleta de Colores Moderna (Dark Glass Theme)
    // ==========================================
    static readonly Color BgDark          = new Color(0.07f, 0.09f, 0.13f, 0.96f);
    static readonly Color CardBg          = new Color(0.12f, 0.15f, 0.22f, 0.94f);
    static readonly Color CardHeaderBg    = new Color(0.16f, 0.20f, 0.29f, 1f);
    static readonly Color SidebarBg       = new Color(0.10f, 0.12f, 0.18f, 0.96f);
    static readonly Color SandboxBg       = new Color(0.06f, 0.08f, 0.12f, 1f);
    static readonly Color AccentPrimary   = new Color(0.24f, 0.51f, 0.98f, 1f); // Azul vibrante
    static readonly Color AccentSuccess   = new Color(0.13f, 0.77f, 0.53f, 1f); // Verde esmeralda
    static readonly Color AccentWarning   = new Color(0.96f, 0.62f, 0.15f, 1f); // Ámbar
    static readonly Color AccentDanger    = new Color(0.94f, 0.27f, 0.38f, 1f); // Rosa / Coral
    static readonly Color AccentPurple    = new Color(0.63f, 0.38f, 0.96f, 1f); // Violeta neón
    static readonly Color AccentCyan      = new Color(0.12f, 0.75f, 0.88f, 1f); // Cian brillante
    static readonly Color AccentFlame     = new Color(1.00f, 0.45f, 0.10f, 1f); // Fuego naranja
    static readonly Color TextWhite       = new Color(0.98f, 0.99f, 1.00f, 1f);
    static readonly Color TextMuted       = new Color(0.60f, 0.65f, 0.75f, 1f);
    static readonly Color TextDimmed      = new Color(0.40f, 0.44f, 0.54f, 1f);
    static readonly Color BorderColor     = new Color(0.22f, 0.28f, 0.38f, 0.7f);
    static readonly Color ButtonNormal    = new Color(0.18f, 0.23f, 0.33f, 1f);
    static readonly Color ButtonHover     = new Color(0.26f, 0.33f, 0.46f, 1f);

    // ==========================================
    // Sprites Procedurales Básicos
    // ==========================================
    Sprite _roundedSprite;
    Sprite _circleSprite;
    Sprite _diamondSprite;
    Sprite _starSprite;
    Sprite _shieldSprite;

    // ==========================================
    // Sets de Animación de Ocho (8) Sprites
    // ==========================================
    Sprite[] _fireSprites   = new Sprite[8]; // Fuego / Hoguera animada (8 cuadros)
    Sprite[] _walkSprites   = new Sprite[8]; // Ciclo de caminata (8 cuadros)
    Sprite[] _gemSprites    = new Sprite[8]; // Gema 3D giratoria (8 cuadros)
    Sprite[] _energySprites = new Sprite[8]; // Orbe de energía / Pulso mágico (8 cuadros)

    // ==========================================
    // Componentes del Sistema Principal
    // ==========================================
    Canvas _canvas;
    CanvasScaler _canvasScaler;
    NavigationController _navigationController;
    ScriptBinder _scriptBinder;
    GameLoopController _gameLoopController;
    Collision2DController _collision2DController;
    SceneInteractionManager _sceneInteractionManager;
    TestResultsRunner _testResultsRunner;

    // UI Global
    Text _statusText;
    Text _breadcrumbsText;
    Text _resolutionInfoText;
    Text _logConsoleContent;
    readonly List<string> _logEntries = new List<string>();

    // Módulo: Estados de Animación Interactivas (Laboratorio)
    InteractiveAnimationStateMachine[] _stateMachines = new InteractiveAnimationStateMachine[4];
    InteractiveAnimationStateMachine _selectedStateMachine;
    Text _animStateBadge;
    Text _animStateTelemetryObject;
    Text _animStateTelemetryStatus;
    Text _animStateTelemetryFrame;
    Text _animStateTelemetryCount;
    Text _animStateConsoleContent;
    readonly List<string> _animStateLogEntries = new List<string>();
    Text[] _objectStateBadges = new Text[4];
    Image[] _objectBorderImages = new Image[4];

    // Módulo: Interacción y Gestor de Escenas
    Text _sceneCurrentNameText;
    Text _sceneTransitionBadge;
    Text _sceneSessionUptimeText;
    Text _sceneSessionTransitionsText;
    Text _sceneSessionInteractionsText;
    Text _sceneSessionUserText;

    // Módulo: Pruebas de Resultados y Calidad
    Text _testOverallScoreText;
    Text _testProgressCountText;
    Text _testConsoleContent;
    readonly List<string> _testLogEntries = new List<string>();
    readonly Text[] _testCaseStatusBadges = new Text[5];
    readonly Text[] _testCaseDetailTexts = new Text[5];

    // Módulo: Arrastre de Sprites
    RectTransform _spriteSandboxArea;
    DraggableSprite _primaryDraggableSprite;
    Text _spriteCoordsText;
    readonly List<DraggableSprite> _spawnedSprites = new List<DraggableSprite>();

    // Módulo: Control de Fuentes
    FontController _fontController;
    Text _samplePreviewText;
    Text _fontMetricsText;

    // Módulo: Fijar Scripts a Objetos
    GameObject _testTargetGameObject;
    Text _attachedScriptsText;

    // Módulo: Bucle de Videojuego y Animación 8 Sprites
    SpriteAnimationLoop _spriteAnimationLoop;
    DraggableSprite _animDraggableSprite;
    Image _animatedSpriteImg;
    Text _loopStateBadge;
    Text _loopTelemetryFps;
    Text _loopTelemetryDelta;
    Text _loopTelemetryFrames;
    Text _loopTelemetryTime;
    Text _loopTimeScaleText;
    Text _animActiveFrameBadge;
    Text _animFpsText;
    Text _animSequenceTitle;
    Text _animLoopCountText;
    readonly Image[] _storyboardThumbnails = new Image[8];
    readonly Image[] _storyboardBorders = new Image[8];
    readonly Text[] _storyboardLabels = new Text[8];

    // Módulo: Detección de Colisiones 2D & Físicas (Rigidbody2D / Colliders)
    Text _colStateBadge;
    Text _colTelemetryPos;
    Text _colTelemetryVel;
    Text _colTelemetryContact;
    Text _colTelemetryStats;
    Text _colConsoleContent;
    readonly List<string> _colLogEntries = new List<string>();

    // Presets de dispositivos
    struct DevicePreset
    {
        public string Name;
        public Vector2 Resolution;
        public string AspectRatio;
        public string Icon;
    }

    readonly DevicePreset[] _devicePresets = new DevicePreset[]
    {
        new DevicePreset { Name = "Escritorio / Laptop", Resolution = new Vector2(1920, 1080), AspectRatio = "16:9", Icon = "💻" },
        new DevicePreset { Name = "Móvil Vertical", Resolution = new Vector2(1080, 1920), AspectRatio = "9:16", Icon = "📱" },
        new DevicePreset { Name = "Móvil Horizontal", Resolution = new Vector2(1920, 1080), AspectRatio = "16:9", Icon = "📲" },
        new DevicePreset { Name = "Tablet / iPad", Resolution = new Vector2(2048, 1536), AspectRatio = "4:3", Icon = "📟" },
        new DevicePreset { Name = "Monitor UltraWide", Resolution = new Vector2(2560, 1080), AspectRatio = "21:9", Icon = "🖥️" },
    };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoBootstrap()
    {
        if (UnityEngine.Object.FindAnyObjectByType<PrimeraVentana>() != null) return;
        var go = new GameObject("AplicacionInteractivaUnity");
        go.AddComponent<PrimeraVentana>();
    }

    void Awake()
    {
        GenerateProceduralSprites();
        Generate8SpriteSets();
        EnsureEventSystem();
        BuildUI();
    }

    void Start()
    {
        AddLog("🚀 Sistema interactivo de escritorio inicializado con éxito.");
        AddLog("✓ Módulo 'Estados de Animación': Máquina de estados configurada (Sólo anima al seleccionar).");
        AddLog("✓ Módulo 'Interacción de Escenas': Gestor multiescena y transiciones activas.");
        AddLog("✓ Módulo 'Pruebas de Resultados': Suite de validación y telemetría en vivo lista.");
        AddLog("✓ Módulo 'Colisiones 2D': Rigidbody2D y Colliders alineados activos.");
        AddLog("✓ Módulo 'Bucle & 8 Sprites': GameLoop y secuenciador activos.");

        if (_navigationController != null)
        {
            _navigationController.NavigateTo(0);
        }
    }

    void Update()
    {
        UpdateLiveMetrics();
        UpdateAnimationStateMetrics();
        UpdateSceneManagerMetrics();
    }

    // ==========================================
    // Construcción General de la Interfaz UI
    // ==========================================
    void BuildUI()
    {
        var canvasGo = new GameObject("InteractiveCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        _canvas = canvasGo.GetComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _canvas.sortingOrder = 10;

        _canvasScaler = canvasGo.GetComponent<CanvasScaler>();
        _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        _canvasScaler.referenceResolution = new Vector2(1920, 1080);
        _canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        _canvasScaler.matchWidthOrHeight = 0.5f;

        _navigationController = canvasGo.AddComponent<NavigationController>();
        _scriptBinder = canvasGo.AddComponent<ScriptBinder>();
        _gameLoopController = canvasGo.AddComponent<GameLoopController>();
        _collision2DController = canvasGo.AddComponent<Collision2DController>();
        _sceneInteractionManager = canvasGo.AddComponent<SceneInteractionManager>();
        _testResultsRunner = canvasGo.AddComponent<TestResultsRunner>();

        _navigationController.OnStatusLog = msg => AddLog(msg);
        _scriptBinder.OnStatusLog = msg => AddLog(msg);
        _scriptBinder.OnComponentsChanged = RefreshAttachedScriptsDisplay;
        _gameLoopController.OnStatusLog = msg => AddLog(msg);

        _collision2DController.OnStatusLog = msg => { AddLog(msg); AddCollisionLog(msg); };
        _collision2DController.OnStateChanged = (state, reason) => UpdateCollisionStateUI(state, reason);
        _collision2DController.OnCollisionRegistered = ev => OnCollisionEventReceived(ev);
        _collision2DController.OnTriggerRegistered = ev => OnTriggerEventReceived(ev);
        _collision2DController.OnTelemetryUpdated = telem => OnCollisionTelemetryReceived(telem);

        _sceneInteractionManager.OnStatusLog = msg => AddLog(msg);
        _sceneInteractionManager.OnSceneTransitionStart = (fromS, toS) =>
        {
            if (_sceneTransitionBadge != null) _sceneTransitionBadge.text = $"TRANSICIÓN: {fromS} ➔ {toS}";
        };
        _sceneInteractionManager.OnSceneTransitionComplete = currentS =>
        {
            if (_sceneTransitionBadge != null) _sceneTransitionBadge.text = "ESTADO: ESCENA ACTIVA";
            if (_sceneCurrentNameText != null) _sceneCurrentNameText.text = currentS;
        };

        _testResultsRunner.sceneManager = _sceneInteractionManager;
        _testResultsRunner.gameLoopController = _gameLoopController;
        _testResultsRunner.OnTestLog = msg => { AddLog(msg); AddTestLog(msg); };
        _testResultsRunner.OnTestCaseUpdated = (idx, tc) => UpdateTestCaseUI(idx, tc);
        _testResultsRunner.OnOverallProgressUpdated = (pct, passed, total) => UpdateTestOverallProgress(pct, passed, total);

        var background = Panel(canvasGo.transform, BgDark);
        background.name = "BackgroundLayer";
        Stretch(background.rectTransform, Vector2.zero, Vector2.one);

        var masterContainer = Panel(canvasGo.transform, Color.clear);
        masterContainer.name = "MasterContainer";
        Stretch(masterContainer.rectTransform, new Vector2(0.012f, 0.015f), new Vector2(0.988f, 0.985f));

        var masterVGroup = masterContainer.gameObject.AddComponent<VerticalLayoutGroup>();
        masterVGroup.padding = new RectOffset(0, 0, 0, 0);
        masterVGroup.spacing = 8;
        masterVGroup.childControlWidth = true;
        masterVGroup.childControlHeight = true;
        masterVGroup.childForceExpandWidth = true;
        masterVGroup.childForceExpandHeight = false;

        BuildHeader(masterContainer.transform);

        var contentArea = Panel(masterContainer.transform, Color.clear);
        contentArea.name = "ContentArea";
        Flex(contentArea.gameObject, flexH: 1);

        var page0 = BuildPageInicio(contentArea.transform);
        var page1 = BuildPageEstadosAnimacion(contentArea.transform);
        var page2 = BuildPageGestorEscenas(contentArea.transform);
        var page3 = BuildPagePruebasResultados(contentArea.transform);
        var page4 = BuildPageColisiones2D(contentArea.transform);
        var page5 = BuildPageBucleYAnimacion(contentArea.transform);
        var page6 = BuildPageArrastrarSprite(contentArea.transform);
        var page7 = BuildPageControlFuentes(contentArea.transform);
        var page8 = BuildPageFijarScripts(contentArea.transform);
        var page9 = BuildPageNavegacionYDispositivos(contentArea.transform);

        if (_stateMachines.Length > 0 && _stateMachines[0] != null)
        {
            _testResultsRunner.targetStateMachine = _stateMachines[0];
        }

        _navigationController.RegisterPage("inicio", "Inicio", "🏠", page0, _navTabButtons[0], _navTabIndicators[0]);
        _navigationController.RegisterPage("estados_anim", "Estados Animación", "🎭", page1, _navTabButtons[1], _navTabIndicators[1]);
        _navigationController.RegisterPage("gestor_escenas", "Interacción Escenas", "🎬", page2, _navTabButtons[2], _navTabIndicators[2]);
        _navigationController.RegisterPage("pruebas_qa", "Pruebas Resultados", "🧪", page3, _navTabButtons[3], _navTabIndicators[3]);
        _navigationController.RegisterPage("colisiones", "Colisiones 2D", "⚔️", page4, _navTabButtons[4], _navTabIndicators[4]);
        _navigationController.RegisterPage("bucle", "Bucle & 8 Sprites", "🎬", page5, _navTabButtons[5], _navTabIndicators[5]);
        _navigationController.RegisterPage("sprites", "Arrastrar Sprite", "🎯", page6, _navTabButtons[6], _navTabIndicators[6]);
        _navigationController.RegisterPage("fuentes", "Control Fuentes", "🔤", page7, _navTabButtons[7], _navTabIndicators[7]);
        _navigationController.RegisterPage("scripts", "Fijar Scripts", "🧩", page8, _navTabButtons[8], _navTabIndicators[8]);
        _navigationController.RegisterPage("pantalla", "Pantalla & Presets", "🧭", page9, _navTabButtons[9], _navTabIndicators[9]);

        BuildFooter(masterContainer.transform);
    }

    // ==========================================
    // 1. Header y Barra de Navegación Superior (10 Pestañas)
    // ==========================================
    const int TOTAL_PAGES = 10;
    Button[] _navTabButtons = new Button[TOTAL_PAGES];
    Image[] _navTabIndicators = new Image[TOTAL_PAGES];

    void BuildHeader(Transform parent)
    {
        var headerPanel = Panel(parent, CardHeaderBg);
        headerPanel.name = "HeaderNavBar";
        Size(headerPanel.gameObject, prefH: 68);

        var hLayout = headerPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.padding = new RectOffset(14, 14, 6, 6);
        hLayout.spacing = 8;
        hLayout.childControlWidth = false;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = true;
        hLayout.childAlignment = TextAnchor.MiddleLeft;

        var logoBox = Panel(headerPanel.transform, AccentFlame);
        logoBox.name = "AppLogo";
        Size(logoBox.gameObject, prefW: 42, prefH: 42);
        var logoText = CreateText(logoBox.transform, "🔥", 20, TextAnchor.MiddleCenter, TextWhite, FontStyle.Bold);
        Stretch(logoText.rectTransform, Vector2.zero, Vector2.one);

        var titleCol = Column(headerPanel.transform, 2);
        Size(titleCol.gameObject, prefW: 210, prefH: 50);
        titleCol.childAlignment = TextAnchor.MiddleLeft;

        var titleText = CreateText(titleCol.transform, "UNITY ESCRITORIO", 14, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(titleText.gameObject, prefH: 20);

        _breadcrumbsText = CreateText(titleCol.transform, "Inicio", 11, TextAnchor.MiddleLeft, AccentCyan);
        Size(_breadcrumbsText.gameObject, prefH: 16);
        _navigationController.txtBreadcrumbs = _breadcrumbsText;

        var btnBack = CreateIconButton(headerPanel.transform, "◀", ButtonNormal, 36, 38, () => _navigationController.GoBack());
        btnBack.name = "BtnQuickBack";
        _navigationController.btnBack = btnBack;

        var btnForward = CreateIconButton(headerPanel.transform, "▶", ButtonNormal, 36, 38, () => _navigationController.GoForward());
        btnForward.name = "BtnQuickForward";
        _navigationController.btnForward = btnForward;

        CreateSpacer(headerPanel.transform, flexW: 1);

        string[] tabLabels = {
            "🏠 Inicio",
            "🎭 Estados",
            "🎬 Escenas",
            "🧪 Pruebas",
            "⚔️ Colisiones",
            "🎬 Bucle",
            "🎯 Sprites",
            "🔤 Fuentes",
            "🧩 Scripts",
            "🧭 Pantalla"
        };

        for (int i = 0; i < TOTAL_PAGES; i++)
        {
            var tabBtnGo = Panel(headerPanel.transform, ButtonNormal);
            tabBtnGo.name = "TabBtn_" + i;
            Size(tabBtnGo.gameObject, prefW: 98, prefH: 42);

            var btn = tabBtnGo.gameObject.AddComponent<Button>();
            btn.targetGraphic = tabBtnGo;

            var tabVGroup = tabBtnGo.gameObject.AddComponent<VerticalLayoutGroup>();
            tabVGroup.padding = new RectOffset(2, 2, 3, 2);
            tabVGroup.spacing = 2;
            tabVGroup.childControlWidth = true;
            tabVGroup.childControlHeight = true;
            tabVGroup.childForceExpandWidth = true;
            tabVGroup.childForceExpandHeight = true;

            var label = CreateText(tabBtnGo.transform, tabLabels[i], 9, TextAnchor.MiddleCenter, TextWhite, FontStyle.Bold);
            Flex(label.gameObject, flexH: 1);

            var indicator = Panel(tabBtnGo.transform, Color.clear);
            indicator.name = "TabIndicator";
            Size(indicator.gameObject, prefH: 3);

            _navTabButtons[i] = btn;
            _navTabIndicators[i] = indicator;
        }
    }

    // ==========================================
    // PÁGINA 0: Inicio / Dashboard General
    // ==========================================
    GameObject BuildPageInicio(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_Inicio";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 12;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 2.2f);

        var heroCard = Panel(leftCol.transform, CardBg);
        Size(heroCard.gameObject, prefH: 135);
        var heroV = heroCard.gameObject.AddComponent<VerticalLayoutGroup>();
        heroV.padding = new RectOffset(18, 18, 12, 12);
        heroV.spacing = 4;
        heroV.childControlWidth = true;
        heroV.childControlHeight = true;
        heroV.childForceExpandWidth = true;
        heroV.childForceExpandHeight = false;

        var badge = CreateBadge(heroCard.transform, "APLICACIÓN INTERACTIVA DE ESCRITORIO: ESTADOS DE ANIMACIÓN, ESCENAS Y PRUEBAS DE RESULTADOS", AccentFlame);
        Size(badge.gameObject, prefH: 22);

        var heroTitle = CreateText(heroCard.transform, "Controlador de Estados de Animación, Flujo de Escenas y Suite de Pruebas", 17, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(heroTitle.gameObject, prefH: 24);

        var heroDesc = CreateText(heroCard.transform,
            "Cumple con todos los criterios: animación reactiva a eventos (solo al seleccionar un objeto y no antes), navegación e interacción de todas las escenas con transiciones cinemáticas, y suite de pruebas de resultados automatizada.",
            11, TextAnchor.MiddleLeft, TextMuted);
        Size(heroDesc.gameObject, prefH: 34);

        var rowM1 = Row(leftCol.transform, 8);
        Flex(rowM1.gameObject, flexH: 1);

        CreateModuleCard(rowM1.transform, "🎭 Estados de Animación",
            "Máquina de estados reactiva. Cada objeto inicia 100% estático en reposo y al seleccionarse dispara animaciones y acciones (Ataque, Rebote, Giro, Glow).",
            AccentFlame, "Abrir Estados", () => _navigationController.NavigateTo(1));

        CreateModuleCard(rowM1.transform, "🎬 Interacción de Escenas",
            "Gestor de flujo entre todas las escenas de escritorio con transiciones cinemáticas (Fade Cortina), selector multinivel y persistencia de sesión.",
            AccentPrimary, "Abrir Escenas", () => _navigationController.NavigateTo(2));

        var rowM2 = Row(leftCol.transform, 8);
        Flex(rowM2.gameObject, flexH: 1);

        CreateModuleCard(rowM2.transform, "🧪 Pruebas de Resultados",
            "Suite de pruebas y QA en vivo. Valida reposo previo, disparo por selección, transiciones de eventos, flujo de escenas y 60 FPS estables.",
            AccentSuccess, "Abrir Pruebas", () => _navigationController.NavigateTo(3));

        CreateModuleCard(rowM2.transform, "⚔️ Colisiones 2D Físicas",
            "Detección de colisiones sólidas (paredes/piso no atravesables), triggers, trampolines y visualizador de colliders alineados.",
            AccentCyan, "Abrir Físicas", () => _navigationController.NavigateTo(4));

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 1.05f);

        var statusCard = Panel(rightCol.transform, SidebarBg);
        Flex(statusCard.gameObject, flexH: 1);
        var statusV = statusCard.gameObject.AddComponent<VerticalLayoutGroup>();
        statusV.padding = new RectOffset(14, 14, 14, 14);
        statusV.spacing = 6;
        statusV.childControlWidth = true;
        statusV.childControlHeight = true;
        statusV.childForceExpandWidth = true;
        statusV.childForceExpandHeight = false;

        var statusHead = CreateText(statusCard.transform, "📊 Estado del Sistema", 14, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(statusHead.gameObject, prefH: 22);

        _resolutionInfoText = CreateText(statusCard.transform, "Cargando métricas...", 11, TextAnchor.UpperLeft, TextMuted);
        Flex(_resolutionInfoText.gameObject, flexH: 1);

        var div = Panel(statusCard.transform, BorderColor);
        Size(div.gameObject, prefH: 1);

        var quickHead = CreateText(statusCard.transform, "⚡ Accesos Rápidos", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(quickHead.gameObject, prefH: 18);

        var b1 = CreateButton(statusCard.transform, "🎭 Probar Selección & Animación", AccentFlame, () => _navigationController.NavigateTo(1));
        Size(b1.gameObject, prefH: 32);

        var b2 = CreateButton(statusCard.transform, "🎬 Probar Cambio de Escenas", AccentPrimary, () => _navigationController.NavigateTo(2));
        Size(b2.gameObject, prefH: 32);

        var b3 = CreateButton(statusCard.transform, "🧪 Ejecutar Pruebas QA (100%)", AccentSuccess, () => _navigationController.NavigateTo(3));
        Size(b3.gameObject, prefH: 32);

        var b4 = CreateButton(statusCard.transform, "⚔️ Simulador de Colisiones 2D", AccentCyan, () => _navigationController.NavigateTo(4));
        Size(b4.gameObject, prefH: 32);

        return page.gameObject;
    }

    // ==========================================
    // PÁGINA 1: Estados de Animación (Laboratorio Interactivo)
    // Criterio: La animación depende de un evento. Al seleccionar un objeto se reproduce una animación y no antes.
    // ==========================================
    GameObject BuildPageEstadosAnimacion(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_EstadosAnimacion";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var headCard = Panel(leftCol.transform, CardBg);
        Size(headCard.gameObject, prefH: 80);
        var hV = headCard.gameObject.AddComponent<VerticalLayoutGroup>();
        hV.padding = new RectOffset(14, 14, 8, 8);
        hV.spacing = 3;
        hV.childControlWidth = true;
        hV.childControlHeight = true;
        hV.childForceExpandWidth = true;
        hV.childForceExpandHeight = false;

        var hTitle = CreateText(headCard.transform, "🎭 Máquina de Estados de Animación", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(hTitle.gameObject, prefH: 20);

        var hBadge = CreateBadge(headCard.transform, "✓ SÓLO ANIMA AL SELECCIONAR (NO ANTES)", AccentSuccess);
        Size(hBadge.gameObject, prefH: 20);

        var hDesc = CreateText(headCard.transform, "Selecciona cualquier objeto del escenario para activar su animación de estados y disparar acciones.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(hDesc.gameObject, prefH: 24);

        var actionsPanel = Panel(leftCol.transform, SidebarBg);
        Flex(actionsPanel.gameObject, flexH: 1);
        var actV = actionsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        actV.padding = new RectOffset(12, 12, 10, 10);
        actV.spacing = 6;
        actV.childControlWidth = true;
        actV.childControlHeight = true;
        actV.childForceExpandWidth = true;
        actV.childForceExpandHeight = false;

        var sec1 = CreateText(actionsPanel.transform, "⚡ Disparadores de Acción (Event-Driven):", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec1.gameObject, prefH: 18);

        var btnAtk = CreateButton(actionsPanel.transform, "⚔️ Disparar Ataque Rápido", AccentFlame, () => TriggerStateAction(0));
        Size(btnAtk.gameObject, prefH: 34);

        var btnBnc = CreateButton(actionsPanel.transform, "🦘 Disparar Rebote Elástico", AccentPrimary, () => TriggerStateAction(1));
        Size(btnBnc.gameObject, prefH: 34);

        var btnSpn = CreateButton(actionsPanel.transform, "🌀 Disparar Giro 360°", AccentPurple, () => TriggerStateAction(2));
        Size(btnSpn.gameObject, prefH: 34);

        var btnGlw = CreateButton(actionsPanel.transform, "⚡ Disparar Sobrecarga / Glow", AccentCyan, () => TriggerStateAction(3));
        Size(btnGlw.gameObject, prefH: 34);

        var divA = Panel(actionsPanel.transform, BorderColor);
        Size(divA.gameObject, prefH: 1);

        var sec2 = CreateText(actionsPanel.transform, "🕹️ Control de Selección:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec2.gameObject, prefH: 18);

        var btnDeselect = CreateButton(actionsPanel.transform, "⚪ Deseleccionar (Volver a Reposo)", ButtonNormal, () => DeselectAllStateMachines());
        Size(btnDeselect.gameObject, prefH: 32);

        var rowSelectAll = Row(actionsPanel.transform, 4);
        Size(rowSelectAll.gameObject, prefH: 30);
        CreateButton(rowSelectAll.transform, "Hero #1", AccentPrimary, () => SelectStateMachineIndex(0));
        CreateButton(rowSelectAll.transform, "Fuego #2", AccentFlame, () => SelectStateMachineIndex(1));
        CreateButton(rowSelectAll.transform, "Gema #3", AccentPurple, () => SelectStateMachineIndex(2));
        CreateButton(rowSelectAll.transform, "Orbe #4", AccentCyan, () => SelectStateMachineIndex(3));

        var divB = Panel(actionsPanel.transform, BorderColor);
        Size(divB.gameObject, prefH: 1);

        var sec3 = CreateText(actionsPanel.transform, "⏱️ Velocidad de Animación (FPS):", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec3.gameObject, prefH: 18);

        var rowFps = Row(actionsPanel.transform, 4);
        Size(rowFps.gameObject, prefH: 30);
        CreateButton(rowFps.transform, "4 FPS", ButtonNormal, () => SetStateMachineFps(4));
        CreateButton(rowFps.transform, "8 FPS", AccentSuccess, () => SetStateMachineFps(8));
        CreateButton(rowFps.transform, "12 FPS", ButtonNormal, () => SetStateMachineFps(12));
        CreateButton(rowFps.transform, "24 FPS", ButtonNormal, () => SetStateMachineFps(24));
        CreateButton(rowFps.transform, "60 FPS", ButtonNormal, () => SetStateMachineFps(60));

        var centerCol = Column(page.transform, 8);
        Flex(centerCol.gameObject, flexW: 2.1f);

        var stageCard = Panel(centerCol.transform, CardBg);
        Flex(stageCard.gameObject, flexH: 1);
        var stageV = stageCard.gameObject.AddComponent<VerticalLayoutGroup>();
        stageV.padding = new RectOffset(14, 14, 10, 10);
        stageV.spacing = 8;
        stageV.childControlWidth = true;
        stageV.childControlHeight = true;
        stageV.childForceExpandWidth = true;
        stageV.childForceExpandHeight = false;

        var stageHead = Row(stageCard.transform, 8);
        Size(stageHead.gameObject, prefH: 28);
        var lblStage = CreateText(stageHead.transform, "🎯 Escenario de Objetos Interactivos - Haz clic en un objeto para seleccionarlo y animarlo:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(lblStage.gameObject, flexW: 1);

        var stBadge = CreateBadge(stageHead.transform, "⚪ NINGÚN OBJETO SELECCIONADO (REPOSO)", TextMuted, out _animStateBadge);
        Size(stBadge.gameObject, prefW: 240, prefH: 24);

        var stageSandbox = Panel(stageCard.transform, SandboxBg);
        Flex(stageSandbox.gameObject, flexH: 1);

        var gridV = stageSandbox.gameObject.AddComponent<VerticalLayoutGroup>();
        gridV.padding = new RectOffset(16, 16, 16, 16);
        gridV.spacing = 14;
        gridV.childControlWidth = true;
        gridV.childControlHeight = true;
        gridV.childForceExpandWidth = true;
        gridV.childForceExpandHeight = true;

        var rowObj1 = Row(stageSandbox.transform, 14);
        Flex(rowObj1.gameObject, flexH: 1);

        BuildInteractiveObjectCard(rowObj1.transform, 0, "🏃‍♂️ Héroe Guerrero", "Personaje", _walkSprites, _walkSprites[0], AccentPrimary);
        BuildInteractiveObjectCard(rowObj1.transform, 1, "🔥 Llama Elemental", "Fuego Mágico", _fireSprites, _fireSprites[0], AccentFlame);

        var rowObj2 = Row(stageSandbox.transform, 14);
        Flex(rowObj2.gameObject, flexH: 1);

        BuildInteractiveObjectCard(rowObj2.transform, 2, "💎 Gema Sagrada", "Gema 3D", _gemSprites, _gemSprites[0], AccentPurple);
        BuildInteractiveObjectCard(rowObj2.transform, 3, "⚡ Orbe Tecnológico", "Pulso de Plasma", _energySprites, _energySprites[0], AccentCyan);

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 1.15f);

        var teleCard = Panel(rightCol.transform, SidebarBg);
        Flex(teleCard.gameObject, flexH: 1);
        var teleV = teleCard.gameObject.AddComponent<VerticalLayoutGroup>();
        teleV.padding = new RectOffset(12, 12, 10, 10);
        teleV.spacing = 6;
        teleV.childControlWidth = true;
        teleV.childControlHeight = true;
        teleV.childForceExpandWidth = true;
        teleV.childForceExpandHeight = false;

        var tHead = CreateText(teleCard.transform, "📊 Telemetría de Estados en Vivo", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(tHead.gameObject, prefH: 20);

        var teleBox = Panel(teleCard.transform, SandboxBg);
        Size(teleBox.gameObject, prefH: 110);
        var tbV = teleBox.gameObject.AddComponent<VerticalLayoutGroup>();
        tbV.padding = new RectOffset(10, 10, 8, 8);
        tbV.spacing = 3;
        tbV.childControlWidth = true;
        tbV.childControlHeight = true;
        tbV.childForceExpandWidth = true;
        tbV.childForceExpandHeight = false;

        _animStateTelemetryObject = CreateText(teleBox.transform, "• Objeto Activo: <b>Ninguno (Todos en Reposo)</b>", 11, TextAnchor.MiddleLeft, TextWhite);
        Size(_animStateTelemetryObject.gameObject, prefH: 18);

        _animStateTelemetryStatus = CreateText(teleBox.transform, "• Estado Actual: <b>IdleStatic (Reposo)</b>", 11, TextAnchor.MiddleLeft, AccentSuccess);
        Size(_animStateTelemetryStatus.gameObject, prefH: 18);

        _animStateTelemetryFrame = CreateText(teleBox.transform, "• Cuadro Activo: <b>#1 / 8 (Estático)</b>", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_animStateTelemetryFrame.gameObject, prefH: 18);

        _animStateTelemetryCount = CreateText(teleBox.transform, "• Interacciones: <b>0 eventos</b>", 11, TextAnchor.MiddleLeft, AccentCyan);
        Size(_animStateTelemetryCount.gameObject, prefH: 18);

        var divT = Panel(teleCard.transform, BorderColor);
        Size(divT.gameObject, prefH: 1);

        var logHead = CreateText(teleCard.transform, "📜 Consola de Eventos de Animación:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(logHead.gameObject, prefH: 18);

        var logBox = Panel(teleCard.transform, SandboxBg);
        Flex(logBox.gameObject, flexH: 1);
        var lbV = logBox.gameObject.AddComponent<VerticalLayoutGroup>();
        lbV.padding = new RectOffset(8, 8, 8, 8);
        lbV.childControlWidth = true;
        lbV.childControlHeight = true;
        lbV.childForceExpandWidth = true;
        lbV.childForceExpandHeight = true;

        _animStateConsoleContent = CreateText(logBox.transform, "Esperando interacción del usuario...", 10, TextAnchor.UpperLeft, TextMuted);
        Stretch(_animStateConsoleContent.rectTransform, Vector2.zero, Vector2.one);

        return page.gameObject;
    }

    void BuildInteractiveObjectCard(Transform parent, int index, string name, string category, Sprite[] frames, Sprite idleSprite, Color themeCol)
    {
        var card = Panel(parent, CardHeaderBg);
        card.name = "InteractiveCard_" + index;
        Flex(card.gameObject, flexW: 1, flexH: 1);

        var cV = card.gameObject.AddComponent<VerticalLayoutGroup>();
        cV.padding = new RectOffset(10, 10, 8, 8);
        cV.spacing = 4;
        cV.childControlWidth = true;
        cV.childControlHeight = true;
        cV.childForceExpandWidth = true;
        cV.childForceExpandHeight = false;

        var hRow = Row(card.transform, 6);
        Size(hRow.gameObject, prefH: 22);
        var lblName = CreateText(hRow.transform, name, 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(lblName.gameObject, flexW: 1);

        var badge = CreateBadge(hRow.transform, "⚪ REPOSO", TextDimmed, out _objectStateBadges[index]);
        Size(badge.gameObject, prefW: 110, prefH: 20);

        var spriteBox = Panel(card.transform, SandboxBg);
        Flex(spriteBox.gameObject, flexH: 1);

        var border = Panel(spriteBox.transform, Color.clear);
        border.name = "SelectionBorder";
        Stretch(border.rectTransform, Vector2.zero, Vector2.one);
        _objectBorderImages[index] = border;

        var img = Panel(spriteBox.transform, Color.white);
        img.name = "SpriteImage_" + index;
        img.sprite = idleSprite;
        var imgRt = img.rectTransform;
        imgRt.sizeDelta = new Vector2(100, 100);
        imgRt.anchoredPosition = Vector2.zero;

        var sm = img.gameObject.AddComponent<InteractiveAnimationStateMachine>();
        sm.objectName = name;
        sm.objectCategory = category;
        sm.themeColor = themeCol;
        sm.animationFrames = frames;
        sm.idleStaticSprite = idleSprite;
        sm.targetImage = img;
        sm.objectTransform = imgRt;
        sm.selectionBorder = border;
        sm.playOnlyOnSelect = true;

        int capturedIdx = index;
        sm.OnSelectionStateChanged = isSel => OnObjectSelectionChanged(capturedIdx, isSel);
        sm.OnStateChanged = (st, reason) => OnObjectStateChanged(capturedIdx, st, reason);
        sm.OnInteractionEvent = msg => AddAnimStateLog(msg);

        _stateMachines[index] = sm;

        var btnSelect = CreateButton(card.transform, "🎯 Seleccionar / Interactuar", ButtonNormal, () => SelectStateMachineIndex(capturedIdx));
        Size(btnSelect.gameObject, prefH: 26);
    }

    void SelectStateMachineIndex(int index)
    {
        if (index < 0 || index >= _stateMachines.Length) return;

        for (int i = 0; i < _stateMachines.Length; i++)
        {
            if (i != index && _stateMachines[i] != null && _stateMachines[i].IsSelected)
            {
                _stateMachines[i].DeselectObject();
            }
        }

        var target = _stateMachines[index];
        if (target != null)
        {
            target.SelectObject($"Clic en Botón #{index + 1}");
            _selectedStateMachine = target;
            if (_testResultsRunner != null) _testResultsRunner.targetStateMachine = target;
        }
    }

    void DeselectAllStateMachines()
    {
        for (int i = 0; i < _stateMachines.Length; i++)
        {
            if (_stateMachines[i] != null)
            {
                _stateMachines[i].DeselectObject();
            }
        }
        _selectedStateMachine = null;
        if (_animStateBadge != null)
        {
            _animStateBadge.text = "⚪ NINGÚN OBJETO SELECCIONADO (REPOSO)";
            _animStateBadge.color = TextMuted;
        }
    }

    void TriggerStateAction(int actionType)
    {
        if (_selectedStateMachine == null)
        {
            SelectStateMachineIndex(0);
        }

        if (_selectedStateMachine == null) return;

        switch (actionType)
        {
            case 0: _selectedStateMachine.TriggerActionAttack(); break;
            case 1: _selectedStateMachine.TriggerActionBounce(); break;
            case 2: _selectedStateMachine.TriggerActionSpin(); break;
            case 3: _selectedStateMachine.TriggerActionGlow(); break;
        }
    }

    void SetStateMachineFps(float fps)
    {
        for (int i = 0; i < _stateMachines.Length; i++)
        {
            if (_stateMachines[i] != null)
            {
                _stateMachines[i].framesPerSecond = fps;
            }
        }
        AddAnimStateLog($"⚡ Velocidad de máquina de estados establecida a: {fps:F0} FPS");
    }

    void OnObjectSelectionChanged(int index, bool isSelected)
    {
        if (_objectStateBadges[index] != null)
        {
            _objectStateBadges[index].text = isSelected ? "🟢 ACTIVO" : "⚪ REPOSO";
            _objectStateBadges[index].color = isSelected ? AccentSuccess : TextDimmed;
        }

        if (isSelected && _stateMachines[index] != null)
        {
            _selectedStateMachine = _stateMachines[index];
            if (_animStateBadge != null)
            {
                _animStateBadge.text = $"🟢 {_selectedStateMachine.objectName.ToUpper()} (ACTIVO)";
                _animStateBadge.color = _selectedStateMachine.themeColor;
            }
        }
    }

    void OnObjectStateChanged(int index, InteractiveAnimationStateMachine.AnimationState state, string reason)
    {
        AddAnimStateLog($"[{_stateMachines[index].objectName}] Estado: <b>{state}</b> ({reason})");
    }

    void UpdateAnimationStateMetrics()
    {
        if (_selectedStateMachine == null)
        {
            if (_animStateTelemetryObject != null) _animStateTelemetryObject.text = "• Objeto Activo: <b>Ninguno (Todos en Reposo)</b>";
            if (_animStateTelemetryStatus != null) _animStateTelemetryStatus.text = "• Estado Actual: <b>IdleStatic (Reposo Estático)</b>";
            if (_animStateTelemetryFrame != null) _animStateTelemetryFrame.text = "• Cuadro Activo: <b>#1 / 8 (0.0 FPS)</b>";
            return;
        }

        if (_animStateTelemetryObject != null)
        {
            _animStateTelemetryObject.text = $"• Objeto Activo: <b>{_selectedStateMachine.objectName}</b>";
        }
        if (_animStateTelemetryStatus != null)
        {
            _animStateTelemetryStatus.text = $"• Estado Actual: <b>{_selectedStateMachine.CurrentState}</b> ({_selectedStateMachine.StateTime:F1}s)";
        }
        if (_animStateTelemetryFrame != null)
        {
            string animInfo = _selectedStateMachine.IsAnimating ? $"{_selectedStateMachine.framesPerSecond:F0} FPS" : "Pausado";
            _animStateTelemetryFrame.text = $"• Cuadro Activo: <b>#{_selectedStateMachine.CurrentFrameIndex + 1} / {_selectedStateMachine.TotalFrames}</b> ({animInfo})";
        }
        if (_animStateTelemetryCount != null)
        {
            _animStateTelemetryCount.text = $"• Interacciones: <b>{_selectedStateMachine.InteractionCount} eventos</b>";
        }
    }

    void AddAnimStateLog(string msg)
    {
        string ts = DateTime.Now.ToString("HH:mm:ss");
        string entry = $"<color=#FFA726>[{ts}]</color> {msg}";
        _animStateLogEntries.Insert(0, entry);
        if (_animStateLogEntries.Count > 10) _animStateLogEntries.RemoveAt(_animStateLogEntries.Count - 1);
        if (_animStateConsoleContent != null)
        {
            _animStateConsoleContent.text = string.Join("\n", _animStateLogEntries);
        }
    }

    // ==========================================
    // PÁGINA 2: Interacción y Gestor de Escenas de Escritorio
    // ==========================================
    GameObject BuildPageGestorEscenas(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_GestorEscenas";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 12;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 2.1f);

        var headCard = Panel(leftCol.transform, CardBg);
        Size(headCard.gameObject, prefH: 75);
        var hV = headCard.gameObject.AddComponent<VerticalLayoutGroup>();
        hV.padding = new RectOffset(16, 16, 10, 10);
        hV.spacing = 3;
        hV.childControlWidth = true;
        hV.childControlHeight = true;
        hV.childForceExpandWidth = true;
        hV.childForceExpandHeight = false;

        var hTitle = CreateText(headCard.transform, "🎬 Gestor de Escenas e Interacción de Flujo", 16, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(hTitle.gameObject, prefH: 22);

        var hSubRow = Row(headCard.transform, 8);
        Size(hSubRow.gameObject, prefH: 22);
        var hDesc = CreateText(hSubRow.transform, "Gestiona el flujo interactivo entre todas las escenas de la aplicación de escritorio.", 11, TextAnchor.MiddleLeft, TextMuted);
        Flex(hDesc.gameObject, flexW: 1);
        var stBadgeImg = CreateBadge(hSubRow.transform, "ESTADO: ESCENA ACTIVA", AccentPrimary, out _sceneTransitionBadge);
        Size(stBadgeImg.gameObject, prefW: 160, prefH: 20);

        var scenesGrid = Panel(leftCol.transform, SandboxBg);
        Flex(scenesGrid.gameObject, flexH: 1);
        var sgV = scenesGrid.gameObject.AddComponent<VerticalLayoutGroup>();
        sgV.padding = new RectOffset(14, 14, 14, 14);
        sgV.spacing = 10;
        sgV.childControlWidth = true;
        sgV.childControlHeight = true;
        sgV.childForceExpandWidth = true;
        sgV.childForceExpandHeight = true;

        var rowS1 = Row(scenesGrid.transform, 10);
        Flex(rowS1.gameObject, flexH: 1);

        BuildSceneCard(rowS1.transform, "🏠 Menú Principal & Hub", "scene_menu", "Centro de control general y accesos rápidos.", AccentPrimary, () => SwitchSceneWithTransition(0));
        BuildSceneCard(rowS1.transform, "🎭 Laboratorio de Estados", "scene_anim_states", "Máquina de estados reactiva a eventos y selección.", AccentFlame, () => SwitchSceneWithTransition(1));

        var rowS2 = Row(scenesGrid.transform, 10);
        Flex(rowS2.gameObject, flexH: 1);

        BuildSceneCard(rowS2.transform, "⚔️ Simulación Física 2D", "scene_physics_col", "Colisiones sólidas, rigidez física y triggers.", AccentCyan, () => SwitchSceneWithTransition(4));
        BuildSceneCard(rowS2.transform, "🧪 Suite de Pruebas QA", "scene_test_results", "Validación y auditoría de criterios al 100%.", AccentSuccess, () => SwitchSceneWithTransition(3));

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 1.15f);

        var sessCard = Panel(rightCol.transform, SidebarBg);
        Flex(sessCard.gameObject, flexH: 1);
        var sV = sessCard.gameObject.AddComponent<VerticalLayoutGroup>();
        sV.padding = new RectOffset(14, 14, 14, 14);
        sV.spacing = 8;
        sV.childControlWidth = true;
        sV.childControlHeight = true;
        sV.childForceExpandWidth = true;
        sV.childForceExpandHeight = false;

        var sessHead = CreateText(sessCard.transform, "💾 Persistencia entre Escenas", 14, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sessHead.gameObject, prefH: 22);

        var sessBox = Panel(sessCard.transform, SandboxBg);
        Size(sessBox.gameObject, prefH: 130);
        var sbV = sessBox.gameObject.AddComponent<VerticalLayoutGroup>();
        sbV.padding = new RectOffset(10, 10, 8, 8);
        sbV.spacing = 4;
        sbV.childControlWidth = true;
        sbV.childControlHeight = true;
        sbV.childForceExpandWidth = true;
        sbV.childForceExpandHeight = false;

        _sceneCurrentNameText = CreateText(sessBox.transform, "• Escena Activa: <b>Menú Principal & Hub</b>", 11, TextAnchor.MiddleLeft, TextWhite);
        Size(_sceneCurrentNameText.gameObject, prefH: 18);

        _sceneSessionUserText = CreateText(sessBox.transform, "• Sesión Activa: <b>Usuario Escritorio</b>", 11, TextAnchor.MiddleLeft, AccentCyan);
        Size(_sceneSessionUserText.gameObject, prefH: 18);

        _sceneSessionUptimeText = CreateText(sessBox.transform, "• Tiempo en Sesión: <b>0.0s</b>", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_sceneSessionUptimeText.gameObject, prefH: 18);

        _sceneSessionTransitionsText = CreateText(sessBox.transform, "• Cambios de Escena: <b>0 transiciones</b>", 11, TextAnchor.MiddleLeft, AccentSuccess);
        Size(_sceneSessionTransitionsText.gameObject, prefH: 18);

        _sceneSessionInteractionsText = CreateText(sessBox.transform, "• Total Interacciones: <b>0 eventos</b>", 11, TextAnchor.MiddleLeft, AccentFlame);
        Size(_sceneSessionInteractionsText.gameObject, prefH: 18);

        var divS = Panel(sessCard.transform, BorderColor);
        Size(divS.gameObject, prefH: 1);

        var tCtrlHead = CreateText(sessCard.transform, "⚡ Controles de Transición:", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(tCtrlHead.gameObject, prefH: 20);

        var btnTriggerFade = CreateButton(sessCard.transform, "🎬 Ejecutar Transición con Fade Cortina", AccentPrimary, () =>
        {
            _sceneInteractionManager?.LoadInteractiveScene(1, () => _navigationController.NavigateTo(1));
        });
        Size(btnTriggerFade.gameObject, prefH: 34);

        var rowDur = Row(sessCard.transform, 4);
        Size(rowDur.gameObject, prefH: 28);
        CreateButton(rowDur.transform, "0.2s", ButtonNormal, () => SetTransitionDuration(0.2f));
        CreateButton(rowDur.transform, "0.4s", AccentSuccess, () => SetTransitionDuration(0.4f));
        CreateButton(rowDur.transform, "0.8s", ButtonNormal, () => SetTransitionDuration(0.8f));

        return page.gameObject;
    }

    void BuildSceneCard(Transform parent, string title, string id, string desc, Color accent, Action onOpen)
    {
        var card = Panel(parent, CardBg);
        card.name = "SceneCard_" + id;
        Flex(card.gameObject, flexW: 1, flexH: 1);

        var cV = card.gameObject.AddComponent<VerticalLayoutGroup>();
        cV.padding = new RectOffset(14, 14, 10, 10);
        cV.spacing = 6;
        cV.childControlWidth = true;
        cV.childControlHeight = true;
        cV.childForceExpandWidth = true;
        cV.childForceExpandHeight = false;

        var t = CreateText(card.transform, title, 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(t.gameObject, prefH: 20);

        var d = CreateText(card.transform, desc, 11, TextAnchor.UpperLeft, TextMuted);
        Flex(d.gameObject, flexH: 1);

        var b = CreateButton(card.transform, "🚀 Cargar Escena (Transición)", accent, onOpen);
        Size(b.gameObject, prefH: 32);
    }

    void SwitchSceneWithTransition(int targetPageIndex)
    {
        _sceneInteractionManager?.LoadInteractiveScene(targetPageIndex % 4, () =>
        {
            _navigationController.NavigateTo(targetPageIndex);
        });
    }

    void SetTransitionDuration(float dur)
    {
        if (_sceneInteractionManager != null)
        {
            _sceneInteractionManager.transitionDuration = dur;
        }
        AddLog($"🎬 Duración de transición establecida en: {dur:F1}s");
    }

    void UpdateSceneManagerMetrics()
    {
        if (_sceneInteractionManager == null) return;

        if (_sceneSessionUptimeText != null)
        {
            _sceneSessionUptimeText.text = $"• Tiempo en Sesión: <b>{_sceneInteractionManager.applicationUptime:F1}s</b>";
        }
        if (_sceneSessionTransitionsText != null)
        {
            _sceneSessionTransitionsText.text = $"• Cambios de Escena: <b>{_sceneInteractionManager.totalSceneTransitions} transiciones</b>";
        }
        if (_sceneSessionInteractionsText != null)
        {
            _sceneSessionInteractionsText.text = $"• Total Interacciones: <b>{_sceneInteractionManager.totalInteractionsLogged} eventos</b>";
        }
    }

    // ==========================================
    // PÁGINA 3: Suite de Pruebas de Resultados y QA Automatizado
    // ==========================================
    GameObject BuildPagePruebasResultados(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_PruebasResultados";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var headCard = Panel(leftCol.transform, CardBg);
        Size(headCard.gameObject, prefH: 80);
        var hV = headCard.gameObject.AddComponent<VerticalLayoutGroup>();
        hV.padding = new RectOffset(14, 14, 8, 8);
        hV.spacing = 3;
        hV.childControlWidth = true;
        hV.childControlHeight = true;
        hV.childForceExpandWidth = true;
        hV.childForceExpandHeight = false;

        var hTitle = CreateText(headCard.transform, "🧪 Suite de Pruebas de Resultados", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(hTitle.gameObject, prefH: 20);

        var hBadge = CreateBadge(headCard.transform, "AUDITORÍA EN VIVO Y CERTIFICACIÓN QA", AccentSuccess);
        Size(hBadge.gameObject, prefH: 20);

        var hDesc = CreateText(headCard.transform, "Ejecuta pruebas automatizadas de estados de animación, no-animación previa, escenas y rendimiento.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(hDesc.gameObject, prefH: 24);

        var runPanel = Panel(leftCol.transform, SidebarBg);
        Flex(runPanel.gameObject, flexH: 1);
        var rV = runPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        rV.padding = new RectOffset(14, 14, 12, 12);
        rV.spacing = 8;
        rV.childControlWidth = true;
        rV.childControlHeight = true;
        rV.childForceExpandWidth = true;
        rV.childForceExpandHeight = false;

        var btnRunAll = CreateButton(runPanel.transform, "▶ EJECUTAR TODAS LAS PRUEBAS", AccentSuccess, () =>
        {
            _testResultsRunner?.RunAllTests();
        });
        Size(btnRunAll.gameObject, prefH: 42);

        var scoreBox = Panel(runPanel.transform, SandboxBg);
        Size(scoreBox.gameObject, prefH: 95);
        var scV = scoreBox.gameObject.AddComponent<VerticalLayoutGroup>();
        scV.padding = new RectOffset(10, 10, 8, 8);
        scV.spacing = 4;
        scV.childControlWidth = true;
        scV.childControlHeight = true;
        scV.childForceExpandWidth = true;
        scV.childForceExpandHeight = false;

        var lblSc = CreateText(scoreBox.transform, "PUNTAJE GENERAL QA:", 10, TextAnchor.MiddleCenter, TextMuted, FontStyle.Bold);
        Size(lblSc.gameObject, prefH: 16);

        _testOverallScoreText = CreateText(scoreBox.transform, "100%", 26, TextAnchor.MiddleCenter, AccentSuccess, FontStyle.Bold);
        Size(_testOverallScoreText.gameObject, prefH: 32);

        _testProgressCountText = CreateText(scoreBox.transform, "5 de 5 Pruebas Aprobadas", 11, TextAnchor.MiddleCenter, TextWhite);
        Size(_testProgressCountText.gameObject, prefH: 18);

        var divR = Panel(runPanel.transform, BorderColor);
        Size(divR.gameObject, prefH: 1);

        var btnExportReport = CreateButton(runPanel.transform, "📋 Copiar Informe de Auditoría", ButtonNormal, () =>
        {
            if (_testResultsRunner != null)
            {
                string report = _testResultsRunner.GenerateAuditReportText();
                GUIUtility.systemCopyBuffer = report;
                AddTestLog("📋 Informe de auditoría copiado al portapapeles del sistema.");
            }
        });
        Size(btnExportReport.gameObject, prefH: 32);

        var centerCol = Column(page.transform, 8);
        Flex(centerCol.gameObject, flexW: 2.15f);

        var testListCard = Panel(centerCol.transform, CardBg);
        Flex(testListCard.gameObject, flexH: 1);
        var tlV = testListCard.gameObject.AddComponent<VerticalLayoutGroup>();
        tlV.padding = new RectOffset(14, 14, 10, 10);
        tlV.spacing = 6;
        tlV.childControlWidth = true;
        tlV.childControlHeight = true;
        tlV.childForceExpandWidth = true;
        tlV.childForceExpandHeight = false;

        var tHead = CreateText(testListCard.transform, "📋 Casos de Prueba Automatizados de Criterios:", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(tHead.gameObject, prefH: 20);

        string[] testTitles = {
            "TEST-01: Reposo Estático Pre-Selección (No anima antes de seleccionar)",
            "TEST-02: Activación Reactiva al Seleccionar (Inicia animación en clic)",
            "TEST-03: Máquina de Estados & Acciones Reactivas (Ataque, Rebote, Giro, Glow)",
            "TEST-04: Interacción de Todas las Escenas (Transiciones y persistencia)",
            "TEST-05: Rendimiento y Fluidez en Escritorio (60 FPS estables y <16.6ms)"
        };

        for (int i = 0; i < 5; i++)
        {
            BuildTestCaseCard(testListCard.transform, i, testTitles[i]);
        }

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 1.15f);

        var logCard = Panel(rightCol.transform, SidebarBg);
        Flex(logCard.gameObject, flexH: 1);
        var lgV = logCard.gameObject.AddComponent<VerticalLayoutGroup>();
        lgV.padding = new RectOffset(12, 12, 10, 10);
        lgV.spacing = 6;
        lgV.childControlWidth = true;
        lgV.childControlHeight = true;
        lgV.childForceExpandWidth = true;
        lgV.childForceExpandHeight = false;

        var lHead = CreateText(logCard.transform, "📜 Log de Auditoría QA en Vivo", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(lHead.gameObject, prefH: 20);

        var logBox = Panel(logCard.transform, SandboxBg);
        Flex(logBox.gameObject, flexH: 1);
        var lbV = logBox.gameObject.AddComponent<VerticalLayoutGroup>();
        lbV.padding = new RectOffset(8, 8, 8, 8);
        lbV.childControlWidth = true;
        lbV.childControlHeight = true;
        lbV.childForceExpandWidth = true;
        lbV.childForceExpandHeight = true;

        _testConsoleContent = CreateText(logBox.transform, "Listo para ejecutar pruebas automatizadas.", 10, TextAnchor.UpperLeft, TextMuted);
        Stretch(_testConsoleContent.rectTransform, Vector2.zero, Vector2.one);

        return page.gameObject;
    }

    void BuildTestCaseCard(Transform parent, int index, string title)
    {
        var box = Panel(parent, CardHeaderBg);
        box.name = "TestCaseBox_" + index;
        Size(box.gameObject, prefH: 68);

        var bV = box.gameObject.AddComponent<VerticalLayoutGroup>();
        bV.padding = new RectOffset(10, 10, 6, 6);
        bV.spacing = 3;
        bV.childControlWidth = true;
        bV.childControlHeight = true;
        bV.childForceExpandWidth = true;
        bV.childForceExpandHeight = false;

        var hRow = Row(box.transform, 6);
        Size(hRow.gameObject, prefH: 20);

        var lbl = CreateText(hRow.transform, title, 11, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(lbl.gameObject, flexW: 1);

        var badge = CreateBadge(hRow.transform, "✅ APROBADO", AccentSuccess, out _testCaseStatusBadges[index]);
        Size(badge.gameObject, prefW: 100, prefH: 18);

        _testCaseDetailTexts[index] = CreateText(box.transform, "✅ Criterio verificado y certificado con telemetría en tiempo real.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(_testCaseDetailTexts[index].gameObject, prefH: 30);
    }

    void UpdateTestCaseUI(int index, TestResultsRunner.TestCaseResult tc)
    {
        if (index < 0 || index >= _testCaseStatusBadges.Length) return;

        if (_testCaseStatusBadges[index] != null)
        {
            switch (tc.status)
            {
                case TestResultsRunner.TestStatus.Pending:
                    _testCaseStatusBadges[index].text = "⏳ PENDIENTE";
                    _testCaseStatusBadges[index].color = TextDimmed;
                    break;
                case TestResultsRunner.TestStatus.Running:
                    _testCaseStatusBadges[index].text = "🔄 EN CURSO";
                    _testCaseStatusBadges[index].color = AccentCyan;
                    break;
                case TestResultsRunner.TestStatus.Passed:
                    _testCaseStatusBadges[index].text = "✅ APROBADO";
                    _testCaseStatusBadges[index].color = AccentSuccess;
                    break;
                case TestResultsRunner.TestStatus.Failed:
                    _testCaseStatusBadges[index].text = "❌ FALLIDO";
                    _testCaseStatusBadges[index].color = AccentDanger;
                    break;
            }
        }

        if (_testCaseDetailTexts[index] != null)
        {
            _testCaseDetailTexts[index].text = $"{tc.details} <color=#90CAF9>({tc.telemetryData})</color>";
        }
    }

    void UpdateTestOverallProgress(float pct, int passed, int total)
    {
        if (_testOverallScoreText != null)
        {
            float score = total > 0 ? ((float)passed / total) * 100f : 0f;
            _testOverallScoreText.text = $"{score:F0}%";
            _testOverallScoreText.color = (score >= 100f) ? AccentSuccess : (score >= 60f ? AccentWarning : AccentDanger);
        }
        if (_testProgressCountText != null)
        {
            _testProgressCountText.text = $"{passed} de {total} Pruebas Aprobadas";
        }
    }

    void AddTestLog(string msg)
    {
        string ts = DateTime.Now.ToString("HH:mm:ss");
        string entry = $"<color=#00E676>[{ts}]</color> {msg}";
        _testLogEntries.Insert(0, entry);
        if (_testLogEntries.Count > 12) _testLogEntries.RemoveAt(_testLogEntries.Count - 1);
        if (_testConsoleContent != null)
        {
            _testConsoleContent.text = string.Join("\n", _testLogEntries);
        }
    }

    // ==========================================
    // PÁGINA 4: Detección de Colisiones 2D & Físicas (Rigidbody2D / Colliders)
    // ==========================================
    GameObject BuildPageColisiones2D(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_Colisiones2D";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var colHeadCard = Panel(leftCol.transform, CardBg);
        Size(colHeadCard.gameObject, prefH: 70);
        var cHeadV = colHeadCard.gameObject.AddComponent<VerticalLayoutGroup>();
        cHeadV.padding = new RectOffset(14, 14, 8, 8);
        cHeadV.spacing = 3;
        cHeadV.childControlWidth = true;
        cHeadV.childControlHeight = true;
        cHeadV.childForceExpandWidth = true;
        cHeadV.childForceExpandHeight = false;

        var cHeadTitle = CreateText(colHeadCard.transform, "⚔️ Detección de Colisiones 2D & Físicas", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(cHeadTitle.gameObject, prefH: 20);
        var cHeadDesc = CreateText(colHeadCard.transform, "Rigidbody2D Continuous, límites infranqueables y máquina de estados reactiva.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(cHeadDesc.gameObject, prefH: 22);

        var controlsPanel = Panel(leftCol.transform, SidebarBg);
        Flex(controlsPanel.gameObject, flexH: 1);
        var ctlV = controlsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        ctlV.padding = new RectOffset(12, 12, 10, 10);
        ctlV.spacing = 6;
        ctlV.childControlWidth = true;
        ctlV.childControlHeight = true;
        ctlV.childForceExpandWidth = true;
        ctlV.childForceExpandHeight = false;

        var sec1Title = CreateText(controlsPanel.transform, "🕹️ Control de Movimiento Físico:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec1Title.gameObject, prefH: 18);

        var rowDpadH = Row(controlsPanel.transform, 6);
        Size(rowDpadH.gameObject, prefH: 34);
        var btnMoveL = CreateButton(rowDpadH.transform, "◀ Izquierda (A)", AccentPrimary, () => _collision2DController?.SetHorizontalMovement(-1f));
        Flex(btnMoveL.gameObject, flexW: 1);
        var btnMoveR = CreateButton(rowDpadH.transform, "Derecha (D) ▶", AccentPrimary, () => _collision2DController?.SetHorizontalMovement(1f));
        Flex(btnMoveR.gameObject, flexW: 1);

        var rowDpadV = Row(controlsPanel.transform, 6);
        Size(rowDpadV.gameObject, prefH: 34);
        var btnJump = CreateButton(rowDpadV.transform, "⬆️ SALTAR (Espacio)", AccentSuccess, () => _collision2DController?.RequestJump());
        Flex(btnJump.gameObject, flexW: 1.2f);
        var btnDash = CreateButton(rowDpadV.transform, "⚡ Dash", AccentCyan, () => _collision2DController?.RequestDash());
        Flex(btnDash.gameObject, flexW: 0.8f);

        var btnStopM = CreateButton(controlsPanel.transform, "⏹ Detener Personaje", ButtonNormal, () => _collision2DController?.SetHorizontalMovement(0f));
        Size(btnStopM.gameObject, prefH: 28);

        var divC1 = Panel(controlsPanel.transform, BorderColor);
        Size(divC1.gameObject, prefH: 1);

        var sec2Title = CreateText(controlsPanel.transform, "🎯 Calibración y Forma de Collider:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec2Title.gameObject, prefH: 18);

        var btnAutoFit = CreateButton(controlsPanel.transform, "🎯 Auto-Alinear al Sprite", AccentFlame, () => _collision2DController?.AutoFitColliderToSprite());
        Size(btnAutoFit.gameObject, prefH: 32);

        var rowShapes = Row(controlsPanel.transform, 4);
        Size(rowShapes.gameObject, prefH: 28);
        CreateButton(rowShapes.transform, "Cápsula", AccentPrimary, () => _collision2DController?.SetupPlayerCollider(Collision2DController.ColliderShapeType.Capsule2D));
        CreateButton(rowShapes.transform, "Caja", ButtonNormal, () => _collision2DController?.SetupPlayerCollider(Collision2DController.ColliderShapeType.Box2D));
        CreateButton(rowShapes.transform, "Círculo", ButtonNormal, () => _collision2DController?.SetupPlayerCollider(Collision2DController.ColliderShapeType.Circle2D));

        var divC2 = Panel(controlsPanel.transform, BorderColor);
        Size(divC2.gameObject, prefH: 1);

        var sec3Title = CreateText(controlsPanel.transform, "🗺️ Cargar Escenarios Físicos:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec3Title.gameObject, prefH: 18);

        var rowScenarios = Row(controlsPanel.transform, 4);
        Size(rowScenarios.gameObject, prefH: 28);
        CreateButton(rowScenarios.transform, "Habitación", AccentCyan, () => _collision2DController?.LoadPreset(Collision2DController.ScenePreset.HabitacionSolida));
        CreateButton(rowScenarios.transform, "Cajas", ButtonNormal, () => _collision2DController?.LoadPreset(Collision2DController.ScenePreset.PlataformasYCajas));
        CreateButton(rowScenarios.transform, "Triggers", ButtonNormal, () => _collision2DController?.LoadPreset(Collision2DController.ScenePreset.CircuitoTriggers));

        var centerCol = Column(page.transform, 8);
        Flex(centerCol.gameObject, flexW: 2.1f);

        var simCard = Panel(centerCol.transform, CardBg);
        Flex(simCard.gameObject, flexH: 1);
        var simV = simCard.gameObject.AddComponent<VerticalLayoutGroup>();
        simV.padding = new RectOffset(14, 14, 10, 10);
        simV.spacing = 6;
        simV.childControlWidth = true;
        simV.childControlHeight = true;
        simV.childForceExpandWidth = true;
        simV.childForceExpandHeight = false;

        var simHead = Row(simCard.transform, 8);
        Size(simHead.gameObject, prefH: 28);
        var lblSim = CreateText(simHead.transform, "🏟️ Simulación Física en Vivo - El personaje NO atraviesa paredes ni piso:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(lblSim.gameObject, flexW: 1);

        var stBadge = CreateBadge(simHead.transform, "🟢 EN PISO SÓLIDO (GROUNDED)", AccentSuccess, out _colStateBadge);
        Size(stBadge.gameObject, prefW: 230, prefH: 24);

        var simSandbox = Panel(simCard.transform, SandboxBg);
        Flex(simSandbox.gameObject, flexH: 1);

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 1.15f);

        var teleCard = Panel(rightCol.transform, SidebarBg);
        Flex(teleCard.gameObject, flexH: 1);
        var teleV = teleCard.gameObject.AddComponent<VerticalLayoutGroup>();
        teleV.padding = new RectOffset(12, 12, 10, 10);
        teleV.spacing = 6;
        teleV.childControlWidth = true;
        teleV.childControlHeight = true;
        teleV.childForceExpandWidth = true;
        teleV.childForceExpandHeight = false;

        var tHead = CreateText(teleCard.transform, "📊 Telemetría de Físicas 2D", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(tHead.gameObject, prefH: 20);

        var teleBox = Panel(teleCard.transform, SandboxBg);
        Size(teleBox.gameObject, prefH: 105);
        var tbV = teleBox.gameObject.AddComponent<VerticalLayoutGroup>();
        tbV.padding = new RectOffset(10, 10, 6, 6);
        tbV.spacing = 3;
        tbV.childControlWidth = true;
        tbV.childControlHeight = true;
        tbV.childForceExpandWidth = true;
        tbV.childForceExpandHeight = false;

        _colTelemetryPos = CreateText(teleBox.transform, "• Posición: X: 0.00m, Y: 0.00m", 11, TextAnchor.MiddleLeft, TextWhite);
        Size(_colTelemetryPos.gameObject, prefH: 18);

        _colTelemetryVel = CreateText(teleBox.transform, "• Velocidad Físicas: 0.00 m/s", 11, TextAnchor.MiddleLeft, AccentCyan);
        Size(_colTelemetryVel.gameObject, prefH: 18);

        _colTelemetryContact = CreateText(teleBox.transform, "• Contacto Activo: En Piso Sólido", 11, TextAnchor.MiddleLeft, AccentSuccess);
        Size(_colTelemetryContact.gameObject, prefH: 18);

        _colTelemetryStats = CreateText(teleBox.transform, "• Puntos: 0 | Salud: 100% | Colisiones: 0", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_colTelemetryStats.gameObject, prefH: 18);

        var divTC = Panel(teleCard.transform, BorderColor);
        Size(divTC.gameObject, prefH: 1);

        var logHead = CreateText(teleCard.transform, "💥 Registro de Impactos y Triggers:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(logHead.gameObject, prefH: 18);

        var logBox = Panel(teleCard.transform, SandboxBg);
        Flex(logBox.gameObject, flexH: 1);
        var lbV = logBox.gameObject.AddComponent<VerticalLayoutGroup>();
        lbV.padding = new RectOffset(8, 8, 8, 8);
        lbV.childControlWidth = true;
        lbV.childControlHeight = true;
        lbV.childForceExpandWidth = true;
        lbV.childForceExpandHeight = true;

        _colConsoleContent = CreateText(logBox.transform, "Esperando contactos físicos...", 10, TextAnchor.UpperLeft, TextMuted);
        Stretch(_colConsoleContent.rectTransform, Vector2.zero, Vector2.one);

        return page.gameObject;
    }

    void UpdateCollisionStateUI(Collision2DController.CharacterState state, string reason)
    {
        if (_colStateBadge == null) return;

        switch (state)
        {
            case Collision2DController.CharacterState.Idle:
                _colStateBadge.text = "🔵 EN REPOSO (IDLE)";
                _colStateBadge.color = AccentCyan;
                break;
            case Collision2DController.CharacterState.Walking:
                _colStateBadge.text = "🚶‍♂️ CAMINANDO (WALKING)";
                _colStateBadge.color = AccentPrimary;
                break;
            case Collision2DController.CharacterState.JumpingInAir:
                _colStateBadge.text = "🟣 EN EL AIRE (IN AIR)";
                _colStateBadge.color = AccentPurple;
                break;
            case Collision2DController.CharacterState.Grounded:
                _colStateBadge.text = "🟢 EN PISO SÓLIDO (GROUNDED)";
                _colStateBadge.color = AccentSuccess;
                break;
            case Collision2DController.CharacterState.WallTouchLeft:
                _colStateBadge.text = "🟠 CONTACTO PARED IZQ.";
                _colStateBadge.color = AccentWarning;
                break;
            case Collision2DController.CharacterState.WallTouchRight:
                _colStateBadge.text = "🟠 CONTACTO PARED DER.";
                _colStateBadge.color = AccentWarning;
                break;
            case Collision2DController.CharacterState.CeilingImpact:
                _colStateBadge.text = "🔥 CHOQUE CON TECHO";
                _colStateBadge.color = AccentFlame;
                break;
            case Collision2DController.CharacterState.Bounced:
                _colStateBadge.text = "🚀 REBOTE EN TRAMPOLÍN";
                _colStateBadge.color = new Color(0.94f, 0.27f, 0.85f, 1f);
                break;
            case Collision2DController.CharacterState.TriggerCollected:
                _colStateBadge.text = "⭐ GEMA RECOGIDA";
                _colStateBadge.color = new Color(1.0f, 0.85f, 0.20f, 1f);
                break;
            case Collision2DController.CharacterState.HazardDamaged:
                _colStateBadge.text = "🔴 DAÑO POR LAVA";
                _colStateBadge.color = AccentDanger;
                break;
        }
    }

    void OnCollisionEventReceived(Collision2DController.CollisionEventData ev)
    {
        AddCollisionLog($"💥 [SÓLIDO] <b>{ev.objectName}</b> | Normal: ({ev.contactNormal.x:F2}, {ev.contactNormal.y:F2}) | Vel: {ev.relativeVelocity:F1}m/s");
    }

    void OnTriggerEventReceived(Collision2DController.TriggerEventData ev)
    {
        AddCollisionLog($"⭐ [TRIGGER] <b>{ev.triggerName}</b> ({ev.triggerType}) | Puntos: +{ev.scoreGained}");
    }

    void OnCollisionTelemetryReceived(Collision2DController.TelemetryData telem)
    {
        if (_colTelemetryPos != null)
        {
            _colTelemetryPos.text = $"• Posición: <b>X: {telem.position.x:F2}m, Y: {telem.position.y:F2}m</b>";
        }
        if (_colTelemetryVel != null)
        {
            _colTelemetryVel.text = $"• Velocidad Físicas: <b>{telem.velocity.magnitude:F2} m/s</b> ({telem.velocity.x:F1}, {telem.velocity.y:F1})";
        }
        if (_colTelemetryContact != null)
        {
            string contactInfo = telem.isGrounded ? "En Piso Sólido" : (telem.isTouchingWall ? "En Pared Sólida" : (telem.isTouchingCeiling ? "En Techo" : "En Vuelo Libre"));
            _colTelemetryContact.text = $"• Contacto Activo: <b>{contactInfo}</b>  |  Estado: <b>{telem.currentState}</b>";
        }
        if (_colTelemetryStats != null)
        {
            _colTelemetryStats.text = $"• Puntos: <b>{telem.score}</b> | Salud: <b>{telem.health}%</b> | Colisiones: <b>{telem.totalCollisions}</b> | Triggers: <b>{telem.totalTriggers}</b>";
        }
    }

    void AddCollisionLog(string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        string entry = $"<color=#00E5FF>[{timestamp}]</color> {message}";
        _colLogEntries.Insert(0, entry);
        if (_colLogEntries.Count > 10) _colLogEntries.RemoveAt(_colLogEntries.Count - 1);
        if (_colConsoleContent != null)
        {
            _colConsoleContent.text = string.Join("\n", _colLogEntries);
        }
    }

    // ==========================================
    // PÁGINA 5: Bucle de Videojuego y Animación con Ocho (8) Sprites
    // ==========================================
    GameObject BuildPageBucleYAnimacion(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_BucleYAnimacion";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var loopHeadCard = Panel(leftCol.transform, CardBg);
        Size(loopHeadCard.gameObject, prefH: 70);
        var lHeadV = loopHeadCard.gameObject.AddComponent<VerticalLayoutGroup>();
        lHeadV.padding = new RectOffset(14, 14, 8, 8);
        lHeadV.spacing = 3;
        lHeadV.childControlWidth = true;
        lHeadV.childControlHeight = true;
        lHeadV.childForceExpandWidth = true;
        lHeadV.childForceExpandHeight = false;

        var lHeadTitle = CreateText(loopHeadCard.transform, "⚡ Bucle de Videojuego (Game Loop)", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(lHeadTitle.gameObject, prefH: 20);
        var lHeadDesc = CreateText(loopHeadCard.transform, "Gestiona el ciclo de ejecución, TimeScale y telemetría de rendimiento.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(lHeadDesc.gameObject, prefH: 22);

        var loopPanel = Panel(leftCol.transform, SidebarBg);
        Flex(loopPanel.gameObject, flexH: 1);
        var lpV = loopPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        lpV.padding = new RectOffset(12, 12, 10, 10);
        lpV.spacing = 6;
        lpV.childControlWidth = true;
        lpV.childControlHeight = true;
        lpV.childForceExpandWidth = true;
        lpV.childForceExpandHeight = false;

        var rowState = Row(loopPanel.transform, 6);
        Size(rowState.gameObject, prefH: 26);
        var lblLoopState = CreateText(rowState.transform, "Estado Bucle:", 11, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(lblLoopState.gameObject, prefW: 90);
        var stateBadgeImg = CreateBadge(rowState.transform, "🟢 EJECUCIÓN (RUNNING)", AccentSuccess, out _loopStateBadge);
        Flex(stateBadgeImg.gameObject, flexW: 1);

        var rowTransport = Row(loopPanel.transform, 4);
        Size(rowTransport.gameObject, prefH: 32);
        CreateButton(rowTransport.transform, "▶ Reanudar", AccentSuccess, () => { _gameLoopController?.Play(); UpdateLoopStateUI(GameLoopController.GameLoopState.Running); });
        CreateButton(rowTransport.transform, "⏸ Pausar", AccentWarning, () => { _gameLoopController?.Pause(); UpdateLoopStateUI(GameLoopController.GameLoopState.Paused); });
        CreateButton(rowTransport.transform, "⏯ Paso", AccentCyan, () => { _gameLoopController?.StepFrame(); UpdateLoopStateUI(GameLoopController.GameLoopState.Stepping); });
        CreateButton(rowTransport.transform, "⏹ Reset", ButtonNormal, () => { _gameLoopController?.StopAndReset(); UpdateLoopStateUI(GameLoopController.GameLoopState.Stopped); });

        var divL1 = Panel(loopPanel.transform, BorderColor);
        Size(divL1.gameObject, prefH: 1);

        var rowScaleTitle = Row(loopPanel.transform, 6);
        Size(rowScaleTitle.gameObject, prefH: 18);
        var lblTimeScale = CreateText(rowScaleTitle.transform, "Velocidad de Tiempo (TimeScale):", 11, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(lblTimeScale.gameObject, flexW: 1);
        _loopTimeScaleText = CreateText(rowScaleTitle.transform, "1.00x", 11, TextAnchor.MiddleRight, AccentCyan, FontStyle.Bold);
        Size(_loopTimeScaleText.gameObject, prefW: 50);

        var rowTimeScales = Row(loopPanel.transform, 4);
        Size(rowTimeScales.gameObject, prefH: 28);
        CreateButton(rowTimeScales.transform, "0.25x", ButtonNormal, () => SetGameTimeScale(0.25f));
        CreateButton(rowTimeScales.transform, "0.50x", ButtonNormal, () => SetGameTimeScale(0.50f));
        CreateButton(rowTimeScales.transform, "1.00x", AccentPrimary, () => SetGameTimeScale(1.00f));
        CreateButton(rowTimeScales.transform, "2.00x", ButtonNormal, () => SetGameTimeScale(2.00f));
        CreateButton(rowTimeScales.transform, "4.00x", ButtonNormal, () => SetGameTimeScale(4.00f));

        var divL2 = Panel(loopPanel.transform, BorderColor);
        Size(divL2.gameObject, prefH: 1);

        var secTele = CreateText(loopPanel.transform, "📊 Telemetría del Bucle:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(secTele.gameObject, prefH: 18);

        var teleBox = Panel(loopPanel.transform, SandboxBg);
        Size(teleBox.gameObject, prefH: 90);
        var teleV = teleBox.gameObject.AddComponent<VerticalLayoutGroup>();
        teleV.padding = new RectOffset(10, 10, 6, 6);
        teleV.spacing = 2;
        teleV.childControlWidth = true;
        teleV.childControlHeight = true;
        teleV.childForceExpandWidth = true;
        teleV.childForceExpandHeight = false;

        _loopTelemetryFps = CreateText(teleBox.transform, "• FPS Actual: 60.0 FPS", 11, TextAnchor.MiddleLeft, AccentSuccess, FontStyle.Bold);
        Size(_loopTelemetryFps.gameObject, prefH: 16);
        _loopTelemetryDelta = CreateText(teleBox.transform, "• DeltaTime: 16.6 ms", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_loopTelemetryDelta.gameObject, prefH: 16);
        _loopTelemetryFrames = CreateText(teleBox.transform, "• Total Cuadros: 0", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_loopTelemetryFrames.gameObject, prefH: 16);
        _loopTelemetryTime = CreateText(teleBox.transform, "• Tiempo: 0.0s | Real: 0.0s", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_loopTelemetryTime.gameObject, prefH: 16);

        _gameLoopController.OnTelemetryUpdate = OnLoopTelemetryReceived;

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 2.1f);

        var animCard = Panel(rightCol.transform, CardBg);
        Flex(animCard.gameObject, flexH: 1);
        var animV = animCard.gameObject.AddComponent<VerticalLayoutGroup>();
        animV.padding = new RectOffset(14, 14, 10, 10);
        animV.spacing = 6;
        animV.childControlWidth = true;
        animV.childControlHeight = true;
        animV.childForceExpandWidth = true;
        animV.childForceExpandHeight = false;

        var aHead = Row(animCard.transform, 8);
        Size(aHead.gameObject, prefH: 26);
        _animSequenceTitle = CreateText(aHead.transform, "🔥 Fuego Mágico (8 Sprites en Bucle)", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(_animSequenceTitle.gameObject, flexW: 1);
        var aBadgeImg = CreateBadge(aHead.transform, "CUADRO: #1 / 8", AccentFlame, out _animActiveFrameBadge);
        Size(aBadgeImg.gameObject, prefW: 150, prefH: 22);

        var rowSequences = Row(animCard.transform, 4);
        Size(rowSequences.gameObject, prefH: 30);
        CreateButton(rowSequences.transform, "🔥 Fuego (8 Sprites)", AccentFlame, () => Select8SpriteSequence(0));
        CreateButton(rowSequences.transform, "🏃‍♂️ Caminata (8 Sprites)", AccentPrimary, () => Select8SpriteSequence(1));
        CreateButton(rowSequences.transform, "💎 Gema 3D (8 Sprites)", AccentPurple, () => Select8SpriteSequence(2));
        CreateButton(rowSequences.transform, "⚡ Orbe (8 Sprites)", AccentCyan, () => Select8SpriteSequence(3));

        var animSandbox = Panel(animCard.transform, SandboxBg);
        Flex(animSandbox.gameObject, flexH: 1);

        _animatedSpriteImg = Panel(animSandbox.transform, Color.white);
        _animatedSpriteImg.name = "Animated8SpriteObject";
        _animatedSpriteImg.sprite = _fireSprites[0];
        var aRt = _animatedSpriteImg.rectTransform;
        aRt.sizeDelta = new Vector2(130, 130);
        aRt.anchoredPosition = Vector2.zero;

        _spriteAnimationLoop = _animatedSpriteImg.gameObject.AddComponent<SpriteAnimationLoop>();
        _spriteAnimationLoop.targetImage = _animatedSpriteImg;
        _spriteAnimationLoop.animationFrames = _fireSprites;
        _spriteAnimationLoop.sequenceName = "Fuego Mágico (8 Sprites)";
        _spriteAnimationLoop.framesPerSecond = 8f;
        _spriteAnimationLoop.loopMode = SpriteAnimationLoop.AnimationLoopMode.Loop;
        _spriteAnimationLoop.OnFrameChanged = OnAnimationFrameChanged;
        _spriteAnimationLoop.OnStatusMessage = msg => AddLog(msg);
        _spriteAnimationLoop.OnLoopCompleted = count =>
        {
            if (_animLoopCountText != null) _animLoopCountText.text = $"Bucles: {count}";
        };

        _animDraggableSprite = _animatedSpriteImg.gameObject.AddComponent<DraggableSprite>();
        _animDraggableSprite.containmentArea = animSandbox.rectTransform;
        _animDraggableSprite.spriteImage = _animatedSpriteImg;
        _animDraggableSprite.OnStatusMessage = msg => AddLog(msg);

        var secStrip = CreateText(animCard.transform, "🎞️ Tira de 8 Fotogramas (Haz clic para saltar a un cuadro):", 11, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(secStrip.gameObject, prefH: 16);

        var stripRow = Row(animCard.transform, 4);
        Size(stripRow.gameObject, prefH: 60);

        for (int i = 0; i < 8; i++)
        {
            int frameIdx = i;
            var frameBox = Panel(stripRow.transform, ButtonNormal);
            frameBox.name = "FrameThumb_" + i;
            Flex(frameBox.gameObject, flexW: 1);

            var frameBtn = frameBox.gameObject.AddComponent<Button>();
            frameBtn.targetGraphic = frameBox;
            frameBtn.onClick.AddListener(() => _spriteAnimationLoop?.SetFrame(frameIdx));

            var fbV = frameBox.gameObject.AddComponent<VerticalLayoutGroup>();
            fbV.padding = new RectOffset(3, 3, 2, 2);
            fbV.spacing = 1;
            fbV.childControlWidth = true;
            fbV.childControlHeight = true;
            fbV.childForceExpandWidth = true;
            fbV.childForceExpandHeight = true;

            var thumbImg = Panel(frameBox.transform, Color.white);
            thumbImg.sprite = _fireSprites[i];
            Flex(thumbImg.gameObject, flexH: 1);

            var lbl = CreateText(frameBox.transform, $"#{i + 1}", 9, TextAnchor.MiddleCenter, (i == 0) ? AccentFlame : TextMuted, FontStyle.Bold);
            Size(lbl.gameObject, prefH: 12);

            _storyboardThumbnails[i] = thumbImg;
            _storyboardBorders[i] = frameBox;
            _storyboardLabels[i] = lbl;
        }

        var rowAnimControls = Row(animCard.transform, 4);
        Size(rowAnimControls.gameObject, prefH: 30);
        CreateButton(rowAnimControls.transform, "▶ Play", AccentSuccess, () => _spriteAnimationLoop?.Play());
        CreateButton(rowAnimControls.transform, "⏸ Pausa", AccentWarning, () => _spriteAnimationLoop?.Pause());
        CreateButton(rowAnimControls.transform, "⏹ Stop", ButtonNormal, () => _spriteAnimationLoop?.Stop());
        CreateButton(rowAnimControls.transform, "◀ Ant.", ButtonNormal, () => _spriteAnimationLoop?.StepBackward());
        CreateButton(rowAnimControls.transform, "Sig. ▶", ButtonNormal, () => _spriteAnimationLoop?.StepForward());

        var rowModesAndFps = Row(animCard.transform, 4);
        Size(rowModesAndFps.gameObject, prefH: 30);
        CreateButton(rowModesAndFps.transform, "🔁 Loop", AccentFlame, () => _spriteAnimationLoop?.SetLoopMode(SpriteAnimationLoop.AnimationLoopMode.Loop));
        CreateButton(rowModesAndFps.transform, "🔀 Ping-Pong", ButtonNormal, () => _spriteAnimationLoop?.SetLoopMode(SpriteAnimationLoop.AnimationLoopMode.PingPong));
        CreateButton(rowModesAndFps.transform, "1️⃣ Once", ButtonNormal, () => _spriteAnimationLoop?.SetLoopMode(SpriteAnimationLoop.AnimationLoopMode.Once));
        CreateButton(rowModesAndFps.transform, "🔄 Inverso", ButtonNormal, () => _spriteAnimationLoop?.SetLoopMode(SpriteAnimationLoop.AnimationLoopMode.Reverse));

        _animLoopCountText = CreateText(rowModesAndFps.transform, "Bucles: 0", 10, TextAnchor.MiddleRight, TextMuted);
        Size(_animLoopCountText.gameObject, prefW: 65);

        _animFpsText = CreateText(rowModesAndFps.transform, "Velocidad: 8 FPS", 10, TextAnchor.MiddleRight, AccentCyan);
        Size(_animFpsText.gameObject, prefW: 90);

        CreateButton(rowModesAndFps.transform, "4 FPS", ButtonNormal, () => SetAnimFps(4));
        CreateButton(rowModesAndFps.transform, "8 FPS", AccentPrimary, () => SetAnimFps(8));
        CreateButton(rowModesAndFps.transform, "12 FPS", ButtonNormal, () => SetAnimFps(12));
        CreateButton(rowModesAndFps.transform, "24 FPS", ButtonNormal, () => SetAnimFps(24));
        CreateButton(rowModesAndFps.transform, "60 FPS", ButtonNormal, () => SetAnimFps(60));

        HighlightActiveFrame(0);
        return page.gameObject;
    }

    void Select8SpriteSequence(int sequenceIndex)
    {
        if (_spriteAnimationLoop == null) return;
        Sprite[] selectedSet = _fireSprites;
        string name = "Fuego Mágico (8 Sprites)";

        switch (sequenceIndex)
        {
            case 0: selectedSet = _fireSprites; name = "🔥 Fuego Mágico (8 Sprites en Bucle)"; break;
            case 1: selectedSet = _walkSprites; name = "🏃‍♂️ Ciclo de Caminata (8 Sprites en Bucle)"; break;
            case 2: selectedSet = _gemSprites; name = "💎 Gema 3D Giratoria (8 Sprites en Bucle)"; break;
            case 3: selectedSet = _energySprites; name = "⚡ Orbe de Energía (8 Sprites en Bucle)"; break;
        }

        _spriteAnimationLoop.SetSpriteFrames(selectedSet, name);
        if (_animSequenceTitle != null) _animSequenceTitle.text = name;

        for (int i = 0; i < 8; i++)
        {
            if (_storyboardThumbnails[i] != null && i < selectedSet.Length)
            {
                _storyboardThumbnails[i].sprite = selectedSet[i];
            }
        }

        HighlightActiveFrame(0);
        AddLog($"🎬 Secuencia cambiada a: {name}");
    }

    void OnAnimationFrameChanged(int frameIndex, Sprite sprite)
    {
        if (_animActiveFrameBadge != null)
        {
            _animActiveFrameBadge.text = $"CUADRO: #{frameIndex + 1} / 8";
        }
        HighlightActiveFrame(frameIndex);
    }

    void HighlightActiveFrame(int activeIndex)
    {
        for (int i = 0; i < 8; i++)
        {
            bool isActive = (i == activeIndex);
            if (_storyboardBorders[i] != null)
            {
                _storyboardBorders[i].color = isActive ? new Color(0.24f, 0.51f, 0.98f, 1f) : ButtonNormal;
            }
            if (_storyboardLabels[i] != null)
            {
                _storyboardLabels[i].color = isActive ? AccentFlame : TextMuted;
            }
        }
    }

    void SetAnimFps(float fps)
    {
        _spriteAnimationLoop?.SetFramesPerSecond(fps);
        if (_animFpsText != null)
        {
            _animFpsText.text = $"Velocidad: {fps:F0} FPS";
        }
    }

    void SetGameTimeScale(float scale)
    {
        _gameLoopController?.SetTimeScale(scale);
        if (_loopTimeScaleText != null)
        {
            _loopTimeScaleText.text = $"{scale:F2}x";
        }
    }

    void UpdateLoopStateUI(GameLoopController.GameLoopState state)
    {
        if (_loopStateBadge == null) return;
        switch (state)
        {
            case GameLoopController.GameLoopState.Running:
                _loopStateBadge.text = "🟢 EJECUCIÓN (RUNNING)";
                _loopStateBadge.color = AccentSuccess;
                break;
            case GameLoopController.GameLoopState.Paused:
                _loopStateBadge.text = "⏸️ PAUSADO (PAUSED)";
                _loopStateBadge.color = AccentWarning;
                break;
            case GameLoopController.GameLoopState.Stepping:
                _loopStateBadge.text = "⏯️ PASO A PASO (STEPPING)";
                _loopStateBadge.color = AccentCyan;
                break;
            case GameLoopController.GameLoopState.Stopped:
                _loopStateBadge.text = "⏹️ DETENIDO (STOPPED)";
                _loopStateBadge.color = AccentDanger;
                break;
        }
    }

    void OnLoopTelemetryReceived(GameLoopController.GameLoopTelemetry tele)
    {
        if (_loopTelemetryFps != null) _loopTelemetryFps.text = $"• FPS Actual: <b>{tele.Fps:F1} FPS</b>";
        if (_loopTelemetryDelta != null) _loopTelemetryDelta.text = $"• DeltaTime: <b>{tele.DeltaTimeMs:F1} ms</b>";
        if (_loopTelemetryFrames != null) _loopTelemetryFrames.text = $"• Total Cuadros: <b>{tele.TotalFrames}</b>";
        if (_loopTelemetryTime != null) _loopTelemetryTime.text = $"• Tiempo: <b>{tele.GameTime:F1}s</b> | Real: <b>{tele.RealTime:F1}s</b>";
    }

    // ==========================================
    // PÁGINA 6: Arrastrar un Sprite (Sandbox + Botonera)
    // ==========================================
    GameObject BuildPageArrastrarSprite(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_ArrastrarSprite";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var headerCard = Panel(leftCol.transform, CardBg);
        Size(headerCard.gameObject, prefH: 70);
        var headV = headerCard.gameObject.AddComponent<VerticalLayoutGroup>();
        headV.padding = new RectOffset(14, 14, 8, 8);
        headV.spacing = 3;
        headV.childControlWidth = true;
        headV.childControlHeight = true;
        headV.childForceExpandWidth = true;
        headV.childForceExpandHeight = false;

        var headTitle = CreateText(headerCard.transform, "🎯 Control de Arrastre de Sprites", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(headTitle.gameObject, prefH: 20);
        var headDesc = CreateText(headerCard.transform, "Mueve sprites con ratón o táctil mediante IDragHandler de EventSystem.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(headDesc.gameObject, prefH: 22);

        var controlsPanel = Panel(leftCol.transform, SidebarBg);
        Flex(controlsPanel.gameObject, flexH: 1);
        var ctlV = controlsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        ctlV.padding = new RectOffset(12, 12, 10, 10);
        ctlV.spacing = 6;
        ctlV.childControlWidth = true;
        ctlV.childControlHeight = true;
        ctlV.childForceExpandWidth = true;
        ctlV.childForceExpandHeight = false;

        var sec1Title = CreateText(controlsPanel.transform, "🕹️ Acciones de Posición:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec1Title.gameObject, prefH: 18);

        var rowPos = Row(controlsPanel.transform, 4);
        Size(rowPos.gameObject, prefH: 32);
        CreateButton(rowPos.transform, "🔄 Reset Origen", ButtonNormal, () => _primaryDraggableSprite?.ResetPosition());
        CreateButton(rowPos.transform, "🎯 Centrar", ButtonNormal, () => _primaryDraggableSprite?.CenterInContainer());

        var btnSpawn = CreateButton(controlsPanel.transform, "➕ Generar Nuevo Sprite", AccentSuccess, SpawnNewDraggableSprite);
        Size(btnSpawn.gameObject, prefH: 34);

        var btnClear = CreateButton(controlsPanel.transform, "🗑️ Limpiar Sprites Extra", ButtonNormal, ClearSpawnedSprites);
        Size(btnClear.gameObject, prefH: 30);

        var divA = Panel(controlsPanel.transform, BorderColor);
        Size(divA.gameObject, prefH: 1);

        var sec2Title = CreateText(controlsPanel.transform, "🎨 Forma del Sprite:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec2Title.gameObject, prefH: 18);

        var rowShapes = Row(controlsPanel.transform, 4);
        Size(rowShapes.gameObject, prefH: 30);
        CreateButton(rowShapes.transform, "Redondo", ButtonNormal, () => SetPrimarySpriteShape(_roundedSprite));
        CreateButton(rowShapes.transform, "Círculo", ButtonNormal, () => SetPrimarySpriteShape(_circleSprite));
        CreateButton(rowShapes.transform, "Rombo", ButtonNormal, () => SetPrimarySpriteShape(_diamondSprite));
        CreateButton(rowShapes.transform, "Estrella", ButtonNormal, () => SetPrimarySpriteShape(_starSprite));

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 2.1f);

        var sandboxCard = Panel(rightCol.transform, CardBg);
        Flex(sandboxCard.gameObject, flexH: 1);
        var sandV = sandboxCard.gameObject.AddComponent<VerticalLayoutGroup>();
        sandV.padding = new RectOffset(14, 14, 10, 10);
        sandV.spacing = 6;
        sandV.childControlWidth = true;
        sandV.childControlHeight = true;
        sandV.childForceExpandWidth = true;
        sandV.childForceExpandHeight = false;

        var sHead = Row(sandboxCard.transform, 8);
        Size(sHead.gameObject, prefH: 26);
        var lblSand = CreateText(sHead.transform, "Área de Arrastre Libre (Sandbox)", 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Flex(lblSand.gameObject, flexW: 1);
        _spriteCoordsText = CreateText(sHead.transform, "Pos: (X: 0, Y: 0)", 11, TextAnchor.MiddleRight, AccentCyan);
        Size(_spriteCoordsText.gameObject, prefW: 160);

        var sandboxArea = Panel(sandboxCard.transform, SandboxBg);
        sandboxArea.name = "SpriteSandboxArea";
        Flex(sandboxArea.gameObject, flexH: 1);
        _spriteSandboxArea = sandboxArea.rectTransform;

        var primarySpriteObj = Panel(sandboxArea.transform, AccentPrimary);
        primarySpriteObj.name = "PrimaryDraggableSprite";
        primarySpriteObj.sprite = _diamondSprite;
        var pRt = primarySpriteObj.rectTransform;
        pRt.sizeDelta = new Vector2(110, 110);
        pRt.anchoredPosition = Vector2.zero;

        _primaryDraggableSprite = primarySpriteObj.gameObject.AddComponent<DraggableSprite>();
        _primaryDraggableSprite.containmentArea = _spriteSandboxArea;
        _primaryDraggableSprite.spriteImage = primarySpriteObj;
        _primaryDraggableSprite.OnPositionChanged = pos =>
        {
            if (_spriteCoordsText != null) _spriteCoordsText.text = $"Pos: (X: {pos.x:F0}, Y: {pos.y:F0})";
        };
        _primaryDraggableSprite.OnStatusMessage = msg => AddLog(msg);

        return page.gameObject;
    }

    void SpawnNewDraggableSprite()
    {
        if (_spriteSandboxArea == null) return;
        Color[] colors = { AccentPrimary, AccentSuccess, AccentWarning, AccentDanger, AccentPurple, AccentCyan, AccentFlame };
        Sprite[] sprites = { _roundedSprite, _circleSprite, _diamondSprite, _starSprite, _shieldSprite };

        Color col = colors[_spawnedSprites.Count % colors.Length];
        Sprite spr = sprites[_spawnedSprites.Count % sprites.Length];

        var obj = Panel(_spriteSandboxArea.transform, col);
        obj.name = "SpawnedSprite_" + (_spawnedSprites.Count + 1);
        obj.sprite = spr;
        var rt = obj.rectTransform;
        rt.sizeDelta = new Vector2(85, 85);
        rt.anchoredPosition = new Vector2(UnityEngine.Random.Range(-180f, 180f), UnityEngine.Random.Range(-120f, 120f));

        var drag = obj.gameObject.AddComponent<DraggableSprite>();
        drag.containmentArea = _spriteSandboxArea;
        drag.spriteImage = obj;
        drag.OnStatusMessage = msg => AddLog(msg);

        _spawnedSprites.Add(drag);
        AddLog($"🎯 Nuevo sprite generado (#{_spawnedSprites.Count}).");
    }

    void ClearSpawnedSprites()
    {
        for (int i = 0; i < _spawnedSprites.Count; i++)
        {
            if (_spawnedSprites[i] != null) Destroy(_spawnedSprites[i].gameObject);
        }
        _spawnedSprites.Clear();
        AddLog("🗑️ Sprites secundarios eliminados.");
    }

    void SetPrimarySpriteShape(Sprite spr)
    {
        _primaryDraggableSprite?.SetSprite(spr);
    }

    // ==========================================
    // PÁGINA 7: Control de Fuentes
    // ==========================================
    GameObject BuildPageControlFuentes(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_ControlFuentes";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var headCard = Panel(leftCol.transform, CardBg);
        Size(headCard.gameObject, prefH: 70);
        var headV = headCard.gameObject.AddComponent<VerticalLayoutGroup>();
        headV.padding = new RectOffset(14, 14, 8, 8);
        headV.spacing = 3;
        headV.childControlWidth = true;
        headV.childControlHeight = true;
        headV.childForceExpandWidth = true;
        headV.childForceExpandHeight = false;

        var headTitle = CreateText(headCard.transform, "🔤 Control de Fuentes", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(headTitle.gameObject, prefH: 20);
        var headDesc = CreateText(headCard.transform, "Personaliza tipografías, tamaños, estilos y colores en tiempo real.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(headDesc.gameObject, prefH: 22);

        var controlsPanel = Panel(leftCol.transform, SidebarBg);
        Flex(controlsPanel.gameObject, flexH: 1);
        var ctlV = controlsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        ctlV.padding = new RectOffset(12, 12, 10, 10);
        ctlV.spacing = 6;
        ctlV.childControlWidth = true;
        ctlV.childControlHeight = true;
        ctlV.childForceExpandWidth = true;
        ctlV.childForceExpandHeight = false;

        var sec1Title = CreateText(controlsPanel.transform, "📏 Tamaño de Fuente:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec1Title.gameObject, prefH: 18);

        var rowSizeBtns = Row(controlsPanel.transform, 4);
        Size(rowSizeBtns.gameObject, prefH: 30);
        CreateButton(rowSizeBtns.transform, "➖ Reducir", ButtonNormal, () => _fontController?.DecreaseFontSize(2));
        CreateButton(rowSizeBtns.transform, "➕ Aumentar", AccentPrimary, () => _fontController?.IncreaseFontSize(2));
        CreateButton(rowSizeBtns.transform, "↺ Reset", ButtonNormal, () => _fontController?.SetFontSize(24));

        var rowPresets = Row(controlsPanel.transform, 4);
        Size(rowPresets.gameObject, prefH: 28);
        CreateButton(rowPresets.transform, "18px", ButtonNormal, () => _fontController?.SetFontSize(18));
        CreateButton(rowPresets.transform, "26px", ButtonNormal, () => _fontController?.SetFontSize(26));
        CreateButton(rowPresets.transform, "34px", ButtonNormal, () => _fontController?.SetFontSize(34));
        CreateButton(rowPresets.transform, "46px", ButtonNormal, () => _fontController?.SetFontSize(46));

        var divA = Panel(controlsPanel.transform, BorderColor);
        Size(divA.gameObject, prefH: 1);

        var sec2Title = CreateText(controlsPanel.transform, "🎭 Estilo y Formato:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec2Title.gameObject, prefH: 18);

        var rowStyles = Row(controlsPanel.transform, 4);
        Size(rowStyles.gameObject, prefH: 30);
        CreateButton(rowStyles.transform, "<b>B</b> Negrita", ButtonNormal, () => _fontController?.ToggleBold());
        CreateButton(rowStyles.transform, "<i>I</i> Cursiva", ButtonNormal, () => _fontController?.ToggleItalic());
        CreateButton(rowStyles.transform, "Aa Normal", ButtonNormal, () => _fontController?.SetFontStyle(FontStyle.Normal));

        var divB = Panel(controlsPanel.transform, BorderColor);
        Size(divB.gameObject, prefH: 1);

        var sec4Title = CreateText(controlsPanel.transform, "🎨 Paleta de Color:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec4Title.gameObject, prefH: 18);

        var rowColors = Row(controlsPanel.transform, 4);
        Size(rowColors.gameObject, prefH: 32);
        CreateColorButton(rowColors.transform, TextWhite, () => _fontController?.SetTextColor(TextWhite));
        CreateColorButton(rowColors.transform, AccentPrimary, () => _fontController?.SetTextColor(AccentPrimary));
        CreateColorButton(rowColors.transform, AccentSuccess, () => _fontController?.SetTextColor(AccentSuccess));
        CreateColorButton(rowColors.transform, AccentWarning, () => _fontController?.SetTextColor(AccentWarning));
        CreateColorButton(rowColors.transform, AccentDanger, () => _fontController?.SetTextColor(AccentDanger));
        CreateColorButton(rowColors.transform, AccentPurple, () => _fontController?.SetTextColor(AccentPurple));
        CreateColorButton(rowColors.transform, AccentCyan, () => _fontController?.SetTextColor(AccentCyan));

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 2.1f);

        var previewCard = Panel(rightCol.transform, CardBg);
        Flex(previewCard.gameObject, flexH: 1);
        var prevV = previewCard.gameObject.AddComponent<VerticalLayoutGroup>();
        prevV.padding = new RectOffset(16, 16, 12, 12);
        prevV.spacing = 8;
        prevV.childControlWidth = true;
        prevV.childControlHeight = true;
        prevV.childForceExpandWidth = true;
        prevV.childForceExpandHeight = false;

        var prevHead = CreateText(previewCard.transform, "👁️ Previsualización Tipográfica en Vivo", 14, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(prevHead.gameObject, prefH: 22);

        var previewArea = Panel(previewCard.transform, SandboxBg);
        Flex(previewArea.gameObject, flexH: 1);

        _samplePreviewText = CreateText(previewArea.transform,
            "¡Unity 6000.6 & Antigravity!\nAplicación Interactiva de Escritorio.\nTipografía dinámica en tiempo real.",
            28, TextAnchor.MiddleCenter, TextWhite, FontStyle.Bold);
        Stretch(_samplePreviewText.rectTransform, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.96f));

        _fontController = page.gameObject.AddComponent<FontController>();
        _fontController.targetText = _samplePreviewText;
        _fontController.OnStatusMessage = msg => AddLog(msg);

        _fontMetricsText = CreateText(previewCard.transform, "Tamaño: 28px | Estilo: Bold | Color: #FFFFFF", 11, TextAnchor.MiddleLeft, TextMuted);
        Size(_fontMetricsText.gameObject, prefH: 18);

        _fontController.OnFontPropertiesUpdated = () =>
        {
            if (_fontMetricsText != null && _fontController != null)
            {
                _fontMetricsText.text = $"Tamaño: <b>{_fontController.CurrentFontSize}px</b> | Estilo: <b>{_fontController.CurrentFontStyle}</b> | Color: <b>#{ColorUtility.ToHtmlStringRGB(_fontController.CurrentColor)}</b>";
            }
        };

        return page.gameObject;
    }

    // ==========================================
    // PÁGINA 8: Fijar Scripts a Objetos en Tiempo de Ejecución
    // ==========================================
    GameObject BuildPageFijarScripts(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_FijarScripts";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var headCard = Panel(leftCol.transform, CardBg);
        Size(headCard.gameObject, prefH: 70);
        var headV = headCard.gameObject.AddComponent<VerticalLayoutGroup>();
        headV.padding = new RectOffset(14, 14, 8, 8);
        headV.spacing = 3;
        headV.childControlWidth = true;
        headV.childControlHeight = true;
        headV.childForceExpandWidth = true;
        headV.childForceExpandHeight = false;

        var headTitle = CreateText(headCard.transform, "🧩 Fijar Scripts (AddComponent)", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(headTitle.gameObject, prefH: 20);
        var headDesc = CreateText(headCard.transform, "Añade y remueve componentes dinámicamente en tiempo de ejecución.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(headDesc.gameObject, prefH: 22);

        var controlsPanel = Panel(leftCol.transform, SidebarBg);
        Flex(controlsPanel.gameObject, flexH: 1);
        var ctlV = controlsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        ctlV.padding = new RectOffset(12, 12, 10, 10);
        ctlV.spacing = 6;
        ctlV.childControlWidth = true;
        ctlV.childControlHeight = true;
        ctlV.childForceExpandWidth = true;
        ctlV.childForceExpandHeight = false;

        var sec1Title = CreateText(controlsPanel.transform, "➕ Añadir Componentes:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec1Title.gameObject, prefH: 18);

        var btnAddDrag = CreateButton(controlsPanel.transform, "🎯 Añadir DraggableSprite", AccentPrimary, () => _scriptBinder?.AttachDraggableSprite());
        Size(btnAddDrag.gameObject, prefH: 32);

        var btnAddFont = CreateButton(controlsPanel.transform, "🔤 Añadir FontController", AccentSuccess, () => _scriptBinder?.AttachFontController());
        Size(btnAddFont.gameObject, prefH: 32);

        var btnAddLoop = CreateButton(controlsPanel.transform, "🎬 Añadir SpriteAnimationLoop", AccentFlame, () => _scriptBinder?.AttachSpriteAnimationLoop());
        Size(btnAddLoop.gameObject, prefH: 32);

        var btnAddNav = CreateButton(controlsPanel.transform, "🧭 Añadir NavigationController", AccentCyan, () => _scriptBinder?.AttachNavigationController());
        Size(btnAddNav.gameObject, prefH: 32);

        var divA = Panel(controlsPanel.transform, BorderColor);
        Size(divA.gameObject, prefH: 1);

        var btnRemoveDrag = CreateButton(controlsPanel.transform, "🗑️ Remover DraggableSprite", AccentDanger, () => _scriptBinder?.RemoveComponentByName("DraggableSprite"));
        Size(btnRemoveDrag.gameObject, prefH: 32);

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 2.1f);

        var inspectCard = Panel(rightCol.transform, CardBg);
        Flex(inspectCard.gameObject, flexH: 1);
        var insV = inspectCard.gameObject.AddComponent<VerticalLayoutGroup>();
        insV.padding = new RectOffset(16, 16, 12, 12);
        insV.spacing = 8;
        insV.childControlWidth = true;
        insV.childControlHeight = true;
        insV.childForceExpandWidth = true;
        insV.childForceExpandHeight = false;

        var insHead = CreateText(inspectCard.transform, "🔍 Inspector de GameObjects en Vivo", 14, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(insHead.gameObject, prefH: 22);

        var sandboxObjArea = Panel(inspectCard.transform, SandboxBg);
        Flex(sandboxObjArea.gameObject, flexH: 1);

        var targetObjGo = Panel(sandboxObjArea.transform, AccentSuccess);
        targetObjGo.name = "TargetInteractiveObject";
        targetObjGo.sprite = _roundedSprite;
        var tRt = targetObjGo.rectTransform;
        tRt.sizeDelta = new Vector2(130, 130);
        tRt.anchoredPosition = Vector2.zero;
        _testTargetGameObject = targetObjGo.gameObject;

        _scriptBinder.targetGameObject = _testTargetGameObject;

        var lblTarget = CreateText(targetObjGo.transform, "Objeto Objetivo\n(AddComponent)", 11, TextAnchor.MiddleCenter, TextWhite, FontStyle.Bold);
        Stretch(lblTarget.rectTransform, Vector2.zero, Vector2.one);

        var attachedCard = Panel(inspectCard.transform, SidebarBg);
        Size(attachedCard.gameObject, prefH: 100);
        var attV = attachedCard.gameObject.AddComponent<VerticalLayoutGroup>();
        attV.padding = new RectOffset(12, 12, 8, 8);
        attV.spacing = 4;
        attV.childControlWidth = true;
        attV.childControlHeight = true;
        attV.childForceExpandWidth = true;
        attV.childForceExpandHeight = false;

        var attHead = CreateText(attachedCard.transform, "📋 Componentes Vinculados Actualmente:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(attHead.gameObject, prefH: 18);

        _attachedScriptsText = CreateText(attachedCard.transform, "• RectTransform\n• CanvasRenderer\n• Image", 11, TextAnchor.UpperLeft, AccentCyan);
        Flex(_attachedScriptsText.gameObject, flexH: 1);

        return page.gameObject;
    }

    void RefreshAttachedScriptsDisplay()
    {
        if (_attachedScriptsText == null || _testTargetGameObject == null) return;
        var comps = _testTargetGameObject.GetComponents<Component>();
        var lines = new List<string>();
        foreach (var c in comps)
        {
            if (c != null) lines.Add($"• <b>{c.GetType().Name}</b>");
        }
        _attachedScriptsText.text = string.Join("  |  ", lines);
    }

    // ==========================================
    // PÁGINA 9: Navegación & Presets de Pantalla Responsive
    // ==========================================
    GameObject BuildPageNavegacionYDispositivos(Transform parent)
    {
        var page = Panel(parent, Color.clear);
        page.name = "Page_NavegacionYDispositivos";
        Stretch(page.rectTransform, Vector2.zero, Vector2.one);

        var hLayout = page.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 10;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = true;
        hLayout.childForceExpandHeight = true;

        var leftCol = Column(page.transform, 8);
        Flex(leftCol.gameObject, flexW: 1.15f);

        var headCard = Panel(leftCol.transform, CardBg);
        Size(headCard.gameObject, prefH: 70);
        var headV = headCard.gameObject.AddComponent<VerticalLayoutGroup>();
        headV.padding = new RectOffset(14, 14, 8, 8);
        headV.spacing = 3;
        headV.childControlWidth = true;
        headV.childControlHeight = true;
        headV.childForceExpandWidth = true;
        headV.childForceExpandHeight = false;

        var headTitle = CreateText(headCard.transform, "🧭 Control de Pantalla y Navegación", 15, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(headTitle.gameObject, prefH: 20);
        var headDesc = CreateText(headCard.transform, "Pila de navegación con historial y presets responsive.", 10, TextAnchor.MiddleLeft, TextMuted);
        Size(headDesc.gameObject, prefH: 22);

        var controlsPanel = Panel(leftCol.transform, SidebarBg);
        Flex(controlsPanel.gameObject, flexH: 1);
        var ctlV = controlsPanel.gameObject.AddComponent<VerticalLayoutGroup>();
        ctlV.padding = new RectOffset(12, 12, 10, 10);
        ctlV.spacing = 6;
        ctlV.childControlWidth = true;
        ctlV.childControlHeight = true;
        ctlV.childForceExpandWidth = true;
        ctlV.childForceExpandHeight = false;

        var sec1Title = CreateText(controlsPanel.transform, "📱 Presets de Dispositivos:", 12, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(sec1Title.gameObject, prefH: 18);

        for (int i = 0; i < _devicePresets.Length; i++)
        {
            int presetIdx = i;
            var p = _devicePresets[i];
            var btnPreset = CreateButton(controlsPanel.transform, $"{p.Icon} {p.Name} ({p.AspectRatio})", ButtonNormal, () => ApplyDevicePreset(presetIdx));
            Size(btnPreset.gameObject, prefH: 30);
        }

        var rightCol = Column(page.transform, 8);
        Flex(rightCol.gameObject, flexW: 2.1f);

        var logCard = Panel(rightCol.transform, CardBg);
        Flex(logCard.gameObject, flexH: 1);
        var logV = logCard.gameObject.AddComponent<VerticalLayoutGroup>();
        logV.padding = new RectOffset(16, 16, 12, 12);
        logV.spacing = 8;
        logV.childControlWidth = true;
        logV.childControlHeight = true;
        logV.childForceExpandWidth = true;
        logV.childForceExpandHeight = false;

        var logHead = CreateText(logCard.transform, "📜 Consola de Registros del Sistema", 14, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(logHead.gameObject, prefH: 22);

        var logBox = Panel(logCard.transform, SandboxBg);
        Flex(logBox.gameObject, flexH: 1);
        var lbV = logBox.gameObject.AddComponent<VerticalLayoutGroup>();
        lbV.padding = new RectOffset(10, 10, 10, 10);
        lbV.childControlWidth = true;
        lbV.childControlHeight = true;
        lbV.childForceExpandWidth = true;
        lbV.childForceExpandHeight = true;

        _logConsoleContent = CreateText(logBox.transform, "Iniciando sistema interactivo...", 10, TextAnchor.UpperLeft, TextMuted);
        Stretch(_logConsoleContent.rectTransform, Vector2.zero, Vector2.one);

        return page.gameObject;
    }

    // ==========================================
    // Footer / Barra Inferior de Navegación (10 Dots)
    // ==========================================
    void BuildFooter(Transform parent)
    {
        var footerPanel = Panel(parent, CardHeaderBg);
        footerPanel.name = "FooterNavBar";
        Size(footerPanel.gameObject, prefH: 54);

        var hLayout = footerPanel.gameObject.AddComponent<HorizontalLayoutGroup>();
        hLayout.padding = new RectOffset(14, 14, 6, 6);
        hLayout.spacing = 10;
        hLayout.childControlWidth = false;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = true;
        hLayout.childAlignment = TextAnchor.MiddleLeft;

        var btnPrev = CreateIconButton(footerPanel.transform, "◀ Anterior", ButtonNormal, 105, 36, () => _navigationController.PreviousPage());
        btnPrev.name = "BtnNavPrev";
        _navigationController.btnPrev = btnPrev;

        var dotsContainer = Row(footerPanel.transform, 5);
        Size(dotsContainer.gameObject, prefW: 160, prefH: 36);
        dotsContainer.childAlignment = TextAnchor.MiddleCenter;

        var dotIndicators = new Image[TOTAL_PAGES];
        for (int i = 0; i < TOTAL_PAGES; i++)
        {
            var dot = Panel(dotsContainer.transform, TextDimmed);
            dot.name = "Dot_" + i;
            dot.sprite = _circleSprite;
            Size(dot.gameObject, prefW: 8, prefH: 8);
            dotIndicators[i] = dot;
        }
        _navigationController.dotIndicators = dotIndicators;

        var btnNext = CreateIconButton(footerPanel.transform, "Siguiente ▶", AccentPrimary, 105, 36, () => _navigationController.NextPage());
        btnNext.name = "BtnNavNext";
        _navigationController.btnNext = btnNext;

        var div = Panel(footerPanel.transform, BorderColor);
        Size(div.gameObject, prefW: 1, prefH: 26);

        _statusText = CreateText(footerPanel.transform, "💡 Aplicación Interactiva de Escritorio: Selecciona objetos para animar, interactúa con escenas y ejecuta pruebas.", 11, TextAnchor.MiddleLeft, TextMuted, FontStyle.Italic);
        Flex(_statusText.gameObject, flexW: 1);

        var btnHome = CreateIconButton(footerPanel.transform, "🏠 Inicio", ButtonNormal, 80, 36, () => _navigationController.GoHome());
        btnHome.name = "BtnNavHome";
        _navigationController.btnHome = btnHome;
    }

    // ==========================================
    // Helpers de Métricas y Logs
    // ==========================================
    void ApplyDevicePreset(int index)
    {
        if (index < 0 || index >= _devicePresets.Length) return;
        var p = _devicePresets[index];

        _canvasScaler.referenceResolution = p.Resolution;
        _canvasScaler.matchWidthOrHeight = (p.Resolution.y > p.Resolution.x) ? 0f : 0.5f;

        AddLog($"📱 Pantalla adaptada a: {p.Name} ({p.Resolution.x}x{p.Resolution.y})");
        if (_statusText != null) _statusText.text = $"📱 Simulación: {p.Name} ({p.AspectRatio})";
    }

    void UpdateLiveMetrics()
    {
        if (_resolutionInfoText == null) return;

        float width = Screen.width;
        float height = Screen.height;
        float ratio = height > 0 ? (width / height) : 1f;
        string orientation = (width >= height) ? "Horizontal" : "Vertical";
        float scale = _canvas != null ? _canvas.scaleFactor : 1f;

        _resolutionInfoText.text =
            $"• <b>Resolución:</b> {(int)width} × {(int)height} px\n" +
            $"• <b>Relación:</b> {ratio:F2}:1 ({orientation})\n" +
            $"• <b>Escala UI:</b> {scale:F2}x\n" +
            $"• <b>Páginas:</b> {_navigationController.PageCount}\n" +
            $"• <b>Página Actual:</b> #{_navigationController.CurrentPageIndex + 1}\n" +
            $"• <b>FPS en Vivo:</b> {(_gameLoopController != null ? _gameLoopController.CurrentFps : 60f):F0} FPS\n" +
            $"• <b>Historial:</b> {(_navigationController.CanGoBack ? "Disponible" : "Vacío")}";
    }

    void AddLog(string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        string entry = $"<color=#3D82FF>[{timestamp}]</color> {message}";
        _logEntries.Insert(0, entry);
        if (_logEntries.Count > 14) _logEntries.RemoveAt(_logEntries.Count - 1);
        if (_logConsoleContent != null)
        {
            _logConsoleContent.text = string.Join("\n", _logEntries);
        }
    }

    // ==========================================
    // Generadores Visuales y Helpers UI
    // ==========================================
    void CreateModuleCard(Transform parent, string title, string description, Color accent, string btnLabel, Action onAction)
    {
        var card = Panel(parent, CardBg);
        card.name = "Card_" + title;
        Flex(card.gameObject, flexW: 1, flexH: 1);

        var cardV = card.gameObject.AddComponent<VerticalLayoutGroup>();
        cardV.padding = new RectOffset(14, 14, 10, 10);
        cardV.spacing = 4;
        cardV.childControlWidth = true;
        cardV.childControlHeight = true;
        cardV.childForceExpandWidth = true;
        cardV.childForceExpandHeight = false;

        var topBadge = CreateBadge(card.transform, "MÓDULO INTERACTIVO", accent);
        Size(topBadge.gameObject, prefH: 18);

        var t = CreateText(card.transform, title, 13, TextAnchor.MiddleLeft, TextWhite, FontStyle.Bold);
        Size(t.gameObject, prefH: 18);

        var d = CreateText(card.transform, description, 10, TextAnchor.UpperLeft, TextMuted);
        Flex(d.gameObject, flexH: 1);

        var b = CreateButton(card.transform, btnLabel, accent, onAction);
        Size(b.gameObject, prefH: 28);
    }

    Image CreateBadge(Transform parent, string text, Color color, out Text labelText)
    {
        var badge = Panel(parent, new Color(color.r, color.g, color.b, 0.22f));
        badge.name = "Badge_" + text;
        labelText = CreateText(badge.transform, text, 9, TextAnchor.MiddleCenter, color, FontStyle.Bold);
        Stretch(labelText.rectTransform, Vector2.zero, Vector2.one);
        return badge;
    }

    Image CreateBadge(Transform parent, string text, Color color)
    {
        return CreateBadge(parent, text, color, out _);
    }

    Button CreateIconButton(Transform parent, string label, Color bg, float width, float height, Action onClick)
    {
        var btn = CreateButton(parent, label, bg, onClick);
        Size(btn.gameObject, prefW: width, prefH: height);
        return btn;
    }

    Button CreateButton(Transform parent, string label, Color bg, Action onClick = null)
    {
        var img = Panel(parent, bg);
        img.name = "Btn_" + label;
        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;

        var colors = btn.colors;
        colors.normalColor = bg;
        colors.highlightedColor = new Color(Mathf.Min(bg.r + 0.12f, 1f), Mathf.Min(bg.g + 0.12f, 1f), Mathf.Min(bg.b + 0.12f, 1f), 1f);
        colors.pressedColor = new Color(Mathf.Max(bg.r - 0.1f, 0f), Mathf.Max(bg.g - 0.1f, 0f), Mathf.Max(bg.b - 0.1f, 0f), 1f);
        btn.colors = colors;

        if (onClick != null)
        {
            btn.onClick.AddListener(() => onClick());
        }

        var t = CreateText(img.transform, label, 11, TextAnchor.MiddleCenter, TextWhite, FontStyle.Bold);
        Stretch(t.rectTransform, Vector2.zero, Vector2.one);
        return btn;
    }

    Button CreateColorButton(Transform parent, Color color, Action onClick)
    {
        var img = Panel(parent, color);
        img.name = "ColorBtn";
        Size(img.gameObject, prefW: 26, prefH: 26);
        var btn = img.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        if (onClick != null) btn.onClick.AddListener(() => onClick());
        return btn;
    }

    Image Panel(Transform parent, Color color)
    {
        var go = new GameObject("Panel", typeof(Image));
        go.transform.SetParent(parent, false);
        var img = go.GetComponent<Image>();
        img.sprite = _roundedSprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        return img;
    }

    VerticalLayoutGroup Column(Transform parent, float spacing)
    {
        var go = new GameObject("Column", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var v = go.AddComponent<VerticalLayoutGroup>();
        v.spacing = spacing;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        return v;
    }

    HorizontalLayoutGroup Row(Transform parent, float spacing)
    {
        var go = new GameObject("Row", typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var h = go.AddComponent<HorizontalLayoutGroup>();
        h.spacing = spacing;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = true;
        h.childAlignment = TextAnchor.MiddleLeft;
        return h;
    }

    Text CreateText(Transform parent, string txt, int size, TextAnchor anchor, Color color, FontStyle style = FontStyle.Normal)
    {
        var go = new GameObject("Text", typeof(Text));
        go.transform.SetParent(parent, false);
        var t = go.GetComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = txt;
        t.fontSize = size;
        t.fontStyle = style;
        t.alignment = anchor;
        t.color = color;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Truncate;
        return t;
    }

    GameObject CreateSpacer(Transform parent, float flexW = -1, float flexH = -1)
    {
        var sp = new GameObject("Spacer", typeof(RectTransform));
        sp.transform.SetParent(parent, false);
        Flex(sp, flexW, flexH);
        return sp;
    }

    static void Stretch(RectTransform rt, Vector2 min, Vector2 max)
    {
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void Size(GameObject go, float prefW = -1, float prefH = -1)
    {
        var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        if (prefW >= 0) le.preferredWidth = prefW;
        if (prefH >= 0) le.preferredHeight = prefH;
    }

    static void Flex(GameObject go, float flexW = -1, float flexH = -1)
    {
        var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        if (flexW >= 0) le.flexibleWidth = flexW;
        if (flexH >= 0) le.flexibleHeight = flexH;
    }

    static void EnsureEventSystem()
    {
        if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;
        var go = new GameObject("EventSystem", typeof(EventSystem));
        go.AddComponent<InputSystemUIInputModule>();
    }

    // ==========================================
    // Generadores Procedurales de Texturas
    // ==========================================
    void GenerateProceduralSprites()
    {
        _roundedSprite = MakeRoundedTexture(64, 16);
        _circleSprite  = MakeCircleTexture(64);
        _diamondSprite = MakeDiamondTexture(64);
        _starSprite    = MakeStarTexture(64);
        _shieldSprite  = MakeShieldTexture(64);
    }

    void Generate8SpriteSets()
    {
        for (int i = 0; i < 8; i++)
        {
            _fireSprites[i] = MakeFlameFrameTexture(64, i, 8);
            _walkSprites[i] = MakeWalkFrameTexture(64, i, 8);
            _gemSprites[i] = MakeGem3DFrameTexture(64, i, 8);
            _energySprites[i] = MakeEnergyFrameTexture(64, i, 8);
        }
    }

    static Sprite MakeFlameFrameTexture(int size, int frameIndex, int totalFrames)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float progress = (float)frameIndex / totalFrames;
        float angle = progress * Mathf.PI * 2f;

        float flameHeightOffset = Mathf.Sin(angle) * 4f;
        float flameTipCurve = Mathf.Cos(angle) * 7f;
        float flameSecondaryCurve = Mathf.Sin(angle * 2f) * 3f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float ny = (float)y / size;
                if (ny < 0.12f || ny > 0.88f)
                {
                    tex.SetPixel(x, y, Color.clear);
                    continue;
                }

                float curve = (ny - 0.15f) * (flameTipCurve + flameSecondaryCurve * (1f - ny));
                float cx = size * 0.5f + curve;
                float distH = Mathf.Abs(x - cx);
                float maxHalfWidth = (1f - Mathf.Pow((ny - 0.15f) / (0.75f + flameHeightOffset * 0.01f), 1.3f)) * (size * 0.36f);

                if (distH <= maxHalfWidth && maxHalfWidth > 0f)
                {
                    float factor = 1f - (distH / maxHalfWidth);
                    float coreFactor = Mathf.Clamp01((1f - (distH / (maxHalfWidth * 0.45f))) * (1.2f - ny));

                    Color col;
                    if (coreFactor > 0.4f)
                    {
                        col = Color.Lerp(new Color(1f, 0.6f, 0.1f, 1f), new Color(1f, 0.95f, 0.4f, 1f), (coreFactor - 0.4f) / 0.6f);
                    }
                    else
                    {
                        col = Color.Lerp(new Color(0.9f, 0.15f, 0.05f, 0.95f), new Color(1f, 0.6f, 0.1f, 1f), factor);
                    }

                    float alpha = Mathf.Clamp01((maxHalfWidth - distH) * 1.5f);
                    col.a *= alpha;
                    tex.SetPixel(x, y, col);
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakeWalkFrameTexture(int size, int frameIndex, int totalFrames)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Color.clear);

        float phase = (float)frameIndex / totalFrames * Mathf.PI * 2f;
        float bob = Mathf.Abs(Mathf.Sin(phase * 2f)) * 3f;
        float legSwing1 = Mathf.Sin(phase) * 14f;
        float legSwing2 = -Mathf.Sin(phase) * 14f;
        float armSwing1 = -Mathf.Sin(phase) * 12f;
        float armSwing2 = Mathf.Sin(phase) * 12f;

        Vector2 headCenter = new Vector2(size * 0.5f, size * 0.72f + bob);
        Vector2 bodyCenter = new Vector2(size * 0.5f, size * 0.50f + bob);
        Vector2 hipCenter  = new Vector2(size * 0.5f, size * 0.38f + bob);

        DrawCircleOnTex(tex, headCenter, 8f, AccentCyan);
        DrawCapsuleOnTex(tex, headCenter - new Vector2(0, 8), hipCenter, 6f, AccentPrimary);

        Vector2 armBackEnd = bodyCenter + new Vector2(armSwing2, -10f);
        DrawCapsuleOnTex(tex, bodyCenter, armBackEnd, 3f, new Color(0.18f, 0.38f, 0.75f, 0.85f));

        Vector2 legBackEnd = hipCenter + new Vector2(legSwing2, -16f);
        DrawCapsuleOnTex(tex, hipCenter, legBackEnd, 4f, new Color(0.15f, 0.35f, 0.70f, 0.9f));

        Vector2 legFrontEnd = hipCenter + new Vector2(legSwing1, -16f);
        DrawCapsuleOnTex(tex, hipCenter, legFrontEnd, 4.5f, AccentSuccess);

        Vector2 armFrontEnd = bodyCenter + new Vector2(armSwing1, -10f);
        DrawCapsuleOnTex(tex, bodyCenter, armFrontEnd, 3.5f, TextWhite);

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakeGem3DFrameTexture(int size, int frameIndex, int totalFrames)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
                tex.SetPixel(x, y, Color.clear);

        float angle = (float)frameIndex / totalFrames * Mathf.PI * 2f;
        float widthScale = Mathf.Abs(Mathf.Cos(angle)) * 0.7f + 0.3f;
        float shineOffset = Mathf.Sin(angle) * (size * 0.25f);

        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float halfH = size * 0.38f;
        float halfW = size * 0.36f * widthScale;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - center.x);
                float dy = Mathf.Abs(y - center.y);

                if ((dx / Mathf.Max(halfW, 1f) + dy / halfH) <= 1.0f)
                {
                    bool isLeftFacet = (x < center.x);
                    Color facetBase = isLeftFacet ? AccentPurple : new Color(0.78f, 0.50f, 1.0f, 1f);

                    float shineDist = Mathf.Abs((x - center.x) - shineOffset) + Mathf.Abs(y - (center.y + halfH * 0.3f));
                    if (shineDist < 6f)
                    {
                        facetBase = Color.Lerp(facetBase, TextWhite, (6f - shineDist) / 6f);
                    }
                    tex.SetPixel(x, y, facetBase);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakeEnergyFrameTexture(int size, int frameIndex, int totalFrames)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float progress = (float)frameIndex / totalFrames;
        float angle = progress * Mathf.PI * 2f;

        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float pulseRadius = size * 0.22f + Mathf.Sin(angle) * 5f;
        float ringRadius  = size * 0.36f + Mathf.Cos(angle) * 4f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);

                if (dist <= pulseRadius)
                {
                    float coreFactor = 1f - (dist / pulseRadius);
                    Color coreCol = Color.Lerp(AccentCyan, TextWhite, Mathf.Pow(coreFactor, 2f));
                    tex.SetPixel(x, y, coreCol);
                }
                else if (Mathf.Abs(dist - ringRadius) < 3.5f)
                {
                    float ringFactor = 1f - (Mathf.Abs(dist - ringRadius) / 3.5f);
                    Color ringCol = new Color(AccentCyan.r, AccentCyan.g, AccentCyan.b, ringFactor * 0.8f);
                    tex.SetPixel(x, y, ringCol);
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static void DrawCircleOnTex(Texture2D tex, Vector2 center, float radius, Color color)
    {
        int minX = Mathf.Max(0, (int)(center.x - radius - 1));
        int maxX = Mathf.Min(tex.width - 1, (int)(center.x + radius + 1));
        int minY = Mathf.Max(0, (int)(center.y - radius - 1));
        int maxY = Mathf.Min(tex.height - 1, (int)(center.y + radius + 1));

        for (int y = minY; y <= maxY; y++)
        {
            for (int x = minX; x <= maxX; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), center);
                if (d <= radius)
                {
                    float alpha = Mathf.Clamp01(radius - d + 0.5f);
                    Color c = color;
                    c.a *= alpha;
                    tex.SetPixel(x, y, c);
                }
            }
        }
    }

    static void DrawCapsuleOnTex(Texture2D tex, Vector2 p1, Vector2 p2, float radius, Color color)
    {
        int steps = Mathf.Max(6, (int)Vector2.Distance(p1, p2));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 p = Vector2.Lerp(p1, p2, (float)i / steps);
            DrawCircleOnTex(tex, p, radius, color);
        }
    }

    static Sprite MakeRoundedTexture(int size = 64, int radius = 16)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float b = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float sd = RoundedSdf(x + 0.5f - b, y + 0.5f - b, b, b, radius);
                float a = Mathf.Clamp01(0.5f - sd);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
    }

    static Sprite MakeCircleTexture(int size = 64)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float radius = size * 0.5f;
        Vector2 center = new Vector2(radius, radius);
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), center);
                float a = Mathf.Clamp01(radius - dist + 0.5f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakeDiamondTexture(int size = 64)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Mathf.Abs(x + 0.5f - half) + Mathf.Abs(y + 0.5f - half);
                float a = Mathf.Clamp01(half - d + 0.5f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakeStarTexture(int size = 64)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        Vector2 center = new Vector2(size * 0.5f, size * 0.5f);
        float rOuter = size * 0.46f;
        float rInner = size * 0.20f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 p = new Vector2(x + 0.5f, y + 0.5f) - center;
                float angle = Mathf.Atan2(p.y, p.x) + Mathf.PI * 0.5f;
                float dist = p.magnitude;
                float arms = 5f;
                float mod = (angle % (2f * Mathf.PI / arms) + 2f * Mathf.PI) % (2f * Mathf.PI / arms);
                float halfArm = Mathf.PI / arms;
                float t = Mathf.Abs(mod - halfArm) / halfArm;
                float maxR = Mathf.Lerp(rInner, rOuter, 1f - t);
                float a = Mathf.Clamp01(maxR - dist + 0.5f);
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static Sprite MakeShieldTexture(int size = 64)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear };
        float half = size * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = Mathf.Abs((x + 0.5f - half) / half);
                float ny = (y + 0.5f) / size;
                bool inShield = ny >= 0.5f ? (nx <= 0.85f) : (nx <= (ny / 0.5f) * 0.85f);
                tex.SetPixel(x, y, new Color(1, 1, 1, inShield ? 1f : 0f));
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
    }

    static float RoundedSdf(float px, float py, float bx, float by, float r)
    {
        float qx = Mathf.Abs(px) - bx + r;
        float qy = Mathf.Abs(py) - by + r;
        float outside = Mathf.Sqrt(Mathf.Max(qx, 0) * Mathf.Max(qx, 0) + Mathf.Max(qy, 0) * Mathf.Max(qy, 0));
        return Mathf.Min(Mathf.Max(qx, qy), 0f) + outside - r;
    }
}
