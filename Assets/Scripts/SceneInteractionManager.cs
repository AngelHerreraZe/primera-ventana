using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestor de Flujo, Transiciones e Interacción de Todas las Escenas para Aplicación Interactiva de Escritorio.
/// Permite:
/// 1. Navegación fluida y reactiva entre todas las escenas de la aplicación.
/// 2. Transiciones cinemáticas (Fade Cortina con barra de progreso y porcentaje).
/// 3. Persistencia de datos de sesión entre escenas (DontDestroyOnLoad / Singleton).
/// 4. Compatibilidad con SceneManager de Unity y con vistas modulares en tiempo de ejecución.
/// </summary>
public class SceneInteractionManager : MonoBehaviour
{
    public static SceneInteractionManager Instance { get; private set; }

    [System.Serializable]
    public class InteractiveSceneInfo
    {
        public string sceneId;
        public string title;
        public string icon;
        public string description;
        public Color accentColor;
        public int buildIndex;
        public string category;
    }

    [Header("Escenas Interactivas Registradas")]
    public List<InteractiveSceneInfo> registeredScenes = new List<InteractiveSceneInfo>();

    [Header("Configuración de Transición")]
    public float transitionDuration = 0.4f;
    public bool enableAudioCue = true;

    [Header("Datos de Sesión Persistentes (Cross-Scene State)")]
    public string activeUserSession = "Usuario Principal";
    public int totalInteractionsLogged = 0;
    public int totalSceneTransitions = 0;
    public float applicationUptime = 0f;
    public string lastVisitedScene = "Menú Principal";

    [Header("Eventos de Interacción entre Escenas")]
    public Action<string, string> OnSceneTransitionStart; // fromScene, toScene
    public Action<float> OnSceneTransitionProgress;       // 0.0f a 1.0f
    public Action<string> OnSceneTransitionComplete;      // currentScene
    public Action<string> OnStatusLog;

    // Componentes visuales de transición
    private Canvas _transitionCanvas;
    private Image _fadeOverlay;
    private Image _progressBar;
    private Text _transitionStatusText;
    private Text _transitionPercentageText;
    private bool _isTransitioning = false;
    private int _currentSceneIndex = 0;

    public int CurrentSceneIndex => _currentSceneIndex;
    public bool IsTransitioning => _isTransitioning;
    public InteractiveSceneInfo CurrentScene => (_currentSceneIndex >= 0 && _currentSceneIndex < registeredScenes.Count) ? registeredScenes[_currentSceneIndex] : null;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        InitializeDefaultScenes();
        BuildTransitionUI();
    }

    void Update()
    {
        applicationUptime += Time.deltaTime;
    }

    private void InitializeDefaultScenes()
    {
        if (registeredScenes.Count == 0)
        {
            registeredScenes.Add(new InteractiveSceneInfo
            {
                sceneId = "scene_menu",
                title = "Menú Principal & Hub Interactivo",
                icon = "🏠",
                description = "Centro de control general de la aplicación de escritorio con accesos rápidos.",
                accentColor = new Color(0.24f, 0.51f, 0.98f, 1f),
                buildIndex = 0,
                category = "Navegación"
            });

            registeredScenes.Add(new InteractiveSceneInfo
            {
                sceneId = "scene_anim_states",
                title = "Laboratorio de Estados de Animación",
                icon = "🎭",
                description = "Máquina de estados reactiva a eventos. Animación activada únicamente al seleccionar el objeto.",
                accentColor = new Color(1.00f, 0.45f, 0.10f, 1f),
                buildIndex = 1,
                category = "Animación"
            });

            registeredScenes.Add(new InteractiveSceneInfo
            {
                sceneId = "scene_physics_col",
                title = "Simulación Física & Colisiones 2D",
                icon = "⚔️",
                description = "Detección de colisiones sólidas, rigidez física, rebotes y prevención de traspaso.",
                accentColor = new Color(0.12f, 0.75f, 0.88f, 1f),
                buildIndex = 2,
                category = "Físicas"
            });

            registeredScenes.Add(new InteractiveSceneInfo
            {
                sceneId = "scene_test_results",
                title = "Suite de Pruebas de Resultados",
                icon = "🧪",
                description = "Auditoría en vivo de criterios de evaluación, rendimiento a 60 FPS y certificación.",
                accentColor = new Color(0.13f, 0.77f, 0.53f, 1f),
                buildIndex = 3,
                category = "Pruebas"
            });
        }
    }

    private void BuildTransitionUI()
    {
        var transGo = new GameObject("SceneTransitionOverlay", typeof(Canvas), typeof(GraphicRaycaster));
        transGo.transform.SetParent(transform, false);

        _transitionCanvas = transGo.GetComponent<Canvas>();
        _transitionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        _transitionCanvas.sortingOrder = 9999; // Capa superior máxima
        _transitionCanvas.enabled = false;

        // Overlay oscuro
        var overlayGo = new GameObject("FadeOverlay", typeof(Image));
        overlayGo.transform.SetParent(transGo.transform, false);
        _fadeOverlay = overlayGo.GetComponent<Image>();
        _fadeOverlay.color = new Color(0.05f, 0.07f, 0.11f, 0f);

        var rt = _fadeOverlay.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero;

        // Contenedor Central de Progreso
        var centerBox = new GameObject("TransitionCenter", typeof(RectTransform), typeof(VerticalLayoutGroup));
        centerBox.transform.SetParent(overlayGo.transform, false);
        var cRt = centerBox.GetComponent<RectTransform>();
        cRt.sizeDelta = new Vector2(480, 140);
        cRt.anchoredPosition = Vector2.zero;

        var vGroup = centerBox.GetComponent<VerticalLayoutGroup>();
        vGroup.padding = new RectOffset(20, 20, 16, 16);
        vGroup.spacing = 10;
        vGroup.childControlWidth = true;
        vGroup.childControlHeight = true;
        vGroup.childForceExpandWidth = true;
        vGroup.childForceExpandHeight = false;

        // Texto de Estado
        var statusGo = new GameObject("StatusText", typeof(Text));
        statusGo.transform.SetParent(centerBox.transform, false);
        _transitionStatusText = statusGo.GetComponent<Text>();
        _transitionStatusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
        _transitionStatusText.fontSize = 16;
        _transitionStatusText.fontStyle = FontStyle.Bold;
        _transitionStatusText.alignment = TextAnchor.MiddleCenter;
        _transitionStatusText.color = Color.white;
        _transitionStatusText.text = "Cargando Escena...";

        // Barra de Progreso Fondo
        var barBg = new GameObject("BarBg", typeof(Image));
        barBg.transform.SetParent(centerBox.transform, false);
        var barBgImg = barBg.GetComponent<Image>();
        barBgImg.color = new Color(0.18f, 0.22f, 0.32f, 0.9f);
        var barBgRt = barBg.GetComponent<RectTransform>();
        barBgRt.sizeDelta = new Vector2(440, 12);

        // Barra de Progreso Relleno
        var barFill = new GameObject("BarFill", typeof(Image));
        barFill.transform.SetParent(barBg.transform, false);
        _progressBar = barFill.GetComponent<Image>();
        _progressBar.color = new Color(0.24f, 0.51f, 0.98f, 1f);
        var barFillRt = _progressBar.rectTransform;
        barFillRt.anchorMin = new Vector2(0, 0);
        barFillRt.anchorMax = new Vector2(0, 1);
        barFillRt.pivot = new Vector2(0, 0.5f);
        barFillRt.sizeDelta = new Vector2(0, 0);

        // Porcentaje
        var pctGo = new GameObject("PctText", typeof(Text));
        pctGo.transform.SetParent(centerBox.transform, false);
        _transitionPercentageText = pctGo.GetComponent<Text>();
        _transitionPercentageText.font = _transitionStatusText.font;
        _transitionPercentageText.fontSize = 13;
        _transitionPercentageText.alignment = TextAnchor.MiddleCenter;
        _transitionPercentageText.color = new Color(0.12f, 0.75f, 0.88f, 1f);
        _transitionPercentageText.text = "0%";
    }

    // ==========================================
    // Transición e Interacción de Escenas
    // ==========================================

    /// <summary>
    /// Cambia interactivamente a una escena con animación cinemática y retención de estado.
    /// </summary>
    public void LoadInteractiveScene(int sceneIndex, Action onSceneReadyCallback = null)
    {
        if (_isTransitioning) return;
        if (sceneIndex < 0 || sceneIndex >= registeredScenes.Count) return;

        StartCoroutine(SceneTransitionRoutine(sceneIndex, onSceneReadyCallback));
    }

    /// <summary>
    /// Cambia de escena buscando por ID o Nombre.
    /// </summary>
    public void LoadInteractiveScene(string sceneIdOrTitle, Action onSceneReadyCallback = null)
    {
        for (int i = 0; i < registeredScenes.Count; i++)
        {
            if (registeredScenes[i].sceneId.Equals(sceneIdOrTitle, StringComparison.OrdinalIgnoreCase) ||
                registeredScenes[i].title.IndexOf(sceneIdOrTitle, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                LoadInteractiveScene(i, onSceneReadyCallback);
                return;
            }
        }
    }

    private IEnumerator SceneTransitionRoutine(int targetSceneIndex, Action onSceneReadyCallback)
    {
        _isTransitioning = true;
        _transitionCanvas.enabled = true;

        string fromName = CurrentScene != null ? CurrentScene.title : "Inicio";
        string toName = registeredScenes[targetSceneIndex].title;

        OnSceneTransitionStart?.Invoke(fromName, toName);
        OnStatusLog?.Invoke($"🎬 Iniciando transición interactiva de escena: '{fromName}' ➔ '{toName}'");

        if (_transitionStatusText != null)
        {
            _transitionStatusText.text = $"Cargando {registeredScenes[targetSceneIndex].icon} {toName}...";
        }

        // 1. Fade Out (Pantalla se oscurece y barra avanza)
        float elapsed = 0f;
        float halfDuration = transitionDuration * 0.5f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = Mathf.Clamp01(elapsed / halfDuration) * 0.5f;
            SetTransitionVisuals(progress, Mathf.Clamp01(elapsed / (halfDuration * 0.6f)));
            yield return null;
        }

        // 2. Ejecutar cambio de estado / callback
        _currentSceneIndex = targetSceneIndex;
        lastVisitedScene = toName;
        totalSceneTransitions++;

        onSceneReadyCallback?.Invoke();

        // 3. Progreso completándose (50% a 100%)
        elapsed = 0f;
        while (elapsed < halfDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float progress = 0.5f + Mathf.Clamp01(elapsed / halfDuration) * 0.5f;
            SetTransitionVisuals(progress, 1f - Mathf.Clamp01(elapsed / halfDuration));
            yield return null;
        }

        SetTransitionVisuals(1f, 0f);
        _transitionCanvas.enabled = false;
        _isTransitioning = false;

        OnSceneTransitionComplete?.Invoke(toName);
        OnStatusLog?.Invoke($"✅ Escena '{toName}' cargada con éxito e interactiva.");
    }

    private void SetTransitionVisuals(float progress, float alpha)
    {
        if (_fadeOverlay != null)
        {
            _fadeOverlay.color = new Color(0.05f, 0.07f, 0.11f, alpha * 0.96f);
        }

        if (_progressBar != null)
        {
            var parentRt = _progressBar.transform.parent.GetComponent<RectTransform>();
            float totalW = parentRt != null ? parentRt.rect.width : 440f;
            _progressBar.rectTransform.sizeDelta = new Vector2(totalW * progress, 0);
        }

        if (_transitionPercentageText != null)
        {
            _transitionPercentageText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
        }

        OnSceneTransitionProgress?.Invoke(progress);
    }

    /// <summary>
    /// Registra una interacción de usuario global para telemetría.
    /// </summary>
    public void LogInteraction(string description)
    {
        totalInteractionsLogged++;
        OnStatusLog?.Invoke($"[Interacción #{totalInteractionsLogged}] {description}");
    }
}
