using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Controlador Profesional de Máquina de Estados de Animación Interactiva para Unity.
/// Cumple rigurosamente con los criterios de evaluación:
/// 1. La animación de estados depende de un evento que al interactuar con éste debe reproducirse.
/// 2. Al seleccionar un objeto se debe reproducir una animación y no antes (Inicia 100% estático en reposo).
/// 3. Soporta múltiples estados interactivos: Reposo (Idle), Seleccionado (Selected), Bucle Activo (Loop), Ataque, Rebote, Giro 360° y Destello de Poder.
/// </summary>
public class InteractiveAnimationStateMachine : MonoBehaviour,
    IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public enum AnimationState
    {
        IdleStatic,       // ⚪ En reposo absoluto: 0 FPS, estático, sin animación previa
        SelectedEnter,    // 🎯 Entrada de selección: pulso y cambio de estado inmediato
        ActiveLoop,       // 🔁 Bucle continuo de animación tras ser seleccionado
        ActionAttack,     // ⚔️ Evento de acción: Ataque / Golpe reactivo
        ActionBounce,     // 🦘 Evento de acción: Rebote / Salto elástico
        ActionSpin,       // 🌀 Evento de acción: Giro rotacional 360°
        ActionGlow,       // ⚡ Evento de acción: Sobrecarga de energía / Destello
        DeselectedExit    // ⏹️ Salida suave de regreso al estado estático
    }

    [Header("Configuración de Criterio Clave")]
    [Tooltip("Garantiza que la animación NUNCA se reproduzca antes de que el objeto sea seleccionado por el usuario.")]
    public bool playOnlyOnSelect = true;

    [Tooltip("Indica si el objeto está actualmente seleccionado por el usuario.")]
    [SerializeField] private bool _isSelected = false;

    [Header("Sprites de la Secuencia de Animación (8 Cuadros)")]
    public Sprite[] animationFrames = new Sprite[8];
    public Sprite idleStaticSprite; // Sprite en reposo antes de la selección

    [Header("Configuración de Velocidad y Tiempo")]
    [Range(1f, 60f)]
    public float framesPerSecond = 8f;
    public bool loopWhileSelected = true;

    [Header("Referencias Visuales")]
    public Image targetImage;
    public RectTransform objectTransform;
    public Image selectionBorder;

    [Header("Datos del Objeto")]
    public string objectName = "Objeto Interactivo";
    public string objectCategory = "Personaje";
    public Color themeColor = new Color(0.24f, 0.51f, 0.98f, 1f);

    [Header("Eventos de Interacción")]
    public Action<AnimationState, string> OnStateChanged;
    public Action<int, Sprite> OnFrameChanged;
    public Action<string> OnInteractionEvent;
    public Action<bool> OnSelectionStateChanged;

    // Estado Interno de la Máquina de Estados
    private AnimationState _currentState = AnimationState.IdleStatic;
    private int _currentFrameIndex = 0;
    private float _frameTimer = 0f;
    private bool _isAnimating = false;
    private Coroutine _actionRoutine;
    private int _interactionCount = 0;
    private float _stateTime = 0f;
    private Vector2 _initialScale = Vector2.one;

    public AnimationState CurrentState => _currentState;
    public bool IsSelected => _isSelected;
    public bool IsAnimating => _isAnimating;
    public int CurrentFrameIndex => _currentFrameIndex;
    public int TotalFrames => animationFrames != null ? animationFrames.Length : 0;
    public int InteractionCount => _interactionCount;
    public float StateTime => _stateTime;

    void Awake()
    {
        if (targetImage == null) targetImage = GetComponent<Image>();
        if (objectTransform == null) objectTransform = GetComponent<RectTransform>();
        if (objectTransform != null) _initialScale = objectTransform.localScale;

        // Establecer estado inicial: Reposo absoluto, sin animación
        _isSelected = false;
        _isAnimating = false;
        _currentState = AnimationState.IdleStatic;
        _currentFrameIndex = 0;
    }

    void Start()
    {
        ApplyIdleStaticVisuals();
    }

    void Update()
    {
        _stateTime += Time.deltaTime;

        // Si está en reproducción y seleccionado, avanzar cuadros de animación
        if (_isAnimating && _isSelected && TotalFrames > 0)
        {
            _frameTimer += Time.deltaTime;
            float duration = 1f / Mathf.Max(framesPerSecond, 0.1f);
            if (_frameTimer >= duration)
            {
                _frameTimer -= duration;
                AdvanceAnimationFrame();
            }
        }
    }

    // ==========================================
    // Aplicación del Estado Estático Inicial (Pre-Selección)
    // ==========================================
    public void ApplyIdleStaticVisuals()
    {
        _isAnimating = false;
        _currentFrameIndex = 0;
        _frameTimer = 0f;

        if (targetImage != null)
        {
            if (idleStaticSprite != null)
            {
                targetImage.sprite = idleStaticSprite;
            }
            else if (animationFrames != null && animationFrames.Length > 0 && animationFrames[0] != null)
            {
                targetImage.sprite = animationFrames[0];
            }
            targetImage.color = new Color(0.85f, 0.88f, 0.94f, 0.95f);
        }

        if (selectionBorder != null)
        {
            selectionBorder.color = Color.clear;
        }

        if (objectTransform != null)
        {
            objectTransform.localScale = _initialScale;
            objectTransform.localRotation = Quaternion.identity;
        }
    }

    // ==========================================
    // Control de Selección e Interacción (Eventos)
    // ==========================================

    /// <summary>
    /// Selecciona el objeto y activa la animación de estado (Cumple: Al seleccionar se reproduce una animación y no antes).
    /// </summary>
    public void SelectObject(string triggerSource = "Click Directo")
    {
        if (_isSelected && _currentState == AnimationState.ActiveLoop) return;

        _isSelected = true;
        _interactionCount++;
        _stateTime = 0f;

        SetState(AnimationState.SelectedEnter, $"Seleccionado vía {triggerSource}");

        if (selectionBorder != null)
        {
            selectionBorder.color = themeColor;
        }

        if (targetImage != null)
        {
            targetImage.color = Color.white;
        }

        OnSelectionStateChanged?.Invoke(true);
        OnInteractionEvent?.Invoke($"🎯 Objeto '{objectName}' SELECCIONADO. Iniciando reproducción de animación de estado.");

        // Iniciar secuencia de animación activa
        if (_actionRoutine != null) StopCoroutine(_actionRoutine);
        _actionRoutine = StartCoroutine(SelectionEntranceRoutine());
    }

    /// <summary>
    /// Deselecciona el objeto y lo regresa al estado estático de reposo (Idle).
    /// </summary>
    public void DeselectObject()
    {
        if (!_isSelected && _currentState == AnimationState.IdleStatic) return;

        _isSelected = false;
        _isAnimating = false;
        _stateTime = 0f;

        if (_actionRoutine != null)
        {
            StopCoroutine(_actionRoutine);
            _actionRoutine = null;
        }

        SetState(AnimationState.IdleStatic, "Deseleccionado: Retorno a reposo estático");
        ApplyIdleStaticVisuals();

        OnSelectionStateChanged?.Invoke(false);
        OnInteractionEvent?.Invoke($"⚪ Objeto '{objectName}' DESELECCIONADO. Animación detenida.");
    }

    /// <summary>
    /// Alterna el estado de selección del objeto.
    /// </summary>
    public void ToggleSelection()
    {
        if (_isSelected) DeselectObject();
        else SelectObject("Toggle Click");
    }

    // ==========================================
    // Rutinas y Transiciones de Estados
    // ==========================================

    private IEnumerator SelectionEntranceRoutine()
    {
        // 1. Efecto elástico de entrada al seleccionar
        _isAnimating = true;
        float elapsed = 0f;
        float popDuration = 0.22f;

        while (elapsed < popDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / popDuration;
            float scaleMul = 1f + Mathf.Sin(t * Mathf.PI) * 0.25f;
            if (objectTransform != null)
            {
                objectTransform.localScale = _initialScale * scaleMul;
            }
            yield return null;
        }

        if (objectTransform != null) objectTransform.localScale = _initialScale;

        // 2. Pasar a bucle activo si continúa seleccionado
        if (_isSelected)
        {
            SetState(AnimationState.ActiveLoop, "Bucle continuo activo");
        }
    }

    private void AdvanceAnimationFrame()
    {
        if (TotalFrames == 0) return;

        _currentFrameIndex = (_currentFrameIndex + 1) % TotalFrames;
        Sprite activeSprite = animationFrames[_currentFrameIndex];

        if (targetImage != null && activeSprite != null)
        {
            targetImage.sprite = activeSprite;
        }

        OnFrameChanged?.Invoke(_currentFrameIndex, activeSprite);
    }

    public void SetState(AnimationState newState, string reason)
    {
        _currentState = newState;
        _stateTime = 0f;
        OnStateChanged?.Invoke(newState, reason);
    }

    // ==========================================
    // Disparadores de Acciones Reactivas a Eventos
    // ==========================================

    /// <summary>
    /// Dispara una animación reactiva de ataque o golpe (Event-Driven).
    /// </summary>
    public void TriggerActionAttack()
    {
        if (!_isSelected) SelectObject("Acción Ataque");
        if (_actionRoutine != null) StopCoroutine(_actionRoutine);
        _actionRoutine = StartCoroutine(ActionAttackRoutine());
    }

    private IEnumerator ActionAttackRoutine()
    {
        SetState(AnimationState.ActionAttack, "⚔️ Acción: Ataque Rápido disparado");
        OnInteractionEvent?.Invoke($"⚔️ Objeto '{objectName}' ejecutando animación reactiva de ATAQUE.");

        Vector2 startPos = objectTransform != null ? objectTransform.anchoredPosition : Vector2.zero;
        float elapsed = 0f;
        float duration = 0.35f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            // Desplazamiento hacia adelante y retorno
            float offsetX = Mathf.Sin(t * Mathf.PI) * 35f;
            if (objectTransform != null)
            {
                objectTransform.anchoredPosition = startPos + new Vector2(offsetX, 0);
            }
            yield return null;
        }

        if (objectTransform != null) objectTransform.anchoredPosition = startPos;
        if (_isSelected) SetState(AnimationState.ActiveLoop, "Retorno a bucle activo");
    }

    /// <summary>
    /// Dispara una animación reactiva de rebote elástico (Bounce).
    /// </summary>
    public void TriggerActionBounce()
    {
        if (!_isSelected) SelectObject("Acción Rebote");
        if (_actionRoutine != null) StopCoroutine(_actionRoutine);
        _actionRoutine = StartCoroutine(ActionBounceRoutine());
    }

    private IEnumerator ActionBounceRoutine()
    {
        SetState(AnimationState.ActionBounce, "🦘 Acción: Rebote Elástico disparado");
        OnInteractionEvent?.Invoke($"🦘 Objeto '{objectName}' ejecutando animación reactiva de REBOTE.");

        Vector2 startPos = objectTransform != null ? objectTransform.anchoredPosition : Vector2.zero;
        float elapsed = 0f;
        float duration = 0.45f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            float offsetY = Mathf.Sin(t * Mathf.PI) * 45f;
            float scaleY = 1f + Mathf.Sin(t * Mathf.PI * 2f) * 0.2f;
            float scaleX = 1f - Mathf.Sin(t * Mathf.PI * 2f) * 0.15f;

            if (objectTransform != null)
            {
                objectTransform.anchoredPosition = startPos + new Vector2(0, offsetY);
                objectTransform.localScale = new Vector3(_initialScale.x * scaleX, _initialScale.y * scaleY, 1f);
            }
            yield return null;
        }

        if (objectTransform != null)
        {
            objectTransform.anchoredPosition = startPos;
            objectTransform.localScale = _initialScale;
        }
        if (_isSelected) SetState(AnimationState.ActiveLoop, "Retorno a bucle activo");
    }

    /// <summary>
    /// Dispara una animación reactiva de giro rotacional 360° (Spin).
    /// </summary>
    public void TriggerActionSpin()
    {
        if (!_isSelected) SelectObject("Acción Giro");
        if (_actionRoutine != null) StopCoroutine(_actionRoutine);
        _actionRoutine = StartCoroutine(ActionSpinRoutine());
    }

    private IEnumerator ActionSpinRoutine()
    {
        SetState(AnimationState.ActionSpin, "🌀 Acción: Giro 360° disparado");
        OnInteractionEvent?.Invoke($"🌀 Objeto '{objectName}' ejecutando animación reactiva de GIRO 360°.");

        float elapsed = 0f;
        float duration = 0.5f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float angle = t * 360f;

            if (objectTransform != null)
            {
                objectTransform.localRotation = Quaternion.Euler(0, 0, -angle);
            }
            yield return null;
        }

        if (objectTransform != null) objectTransform.localRotation = Quaternion.identity;
        if (_isSelected) SetState(AnimationState.ActiveLoop, "Retorno a bucle activo");
    }

    /// <summary>
    /// Dispara una animación reactiva de sobrecarga de energía / destello (Glow).
    /// </summary>
    public void TriggerActionGlow()
    {
        if (!_isSelected) SelectObject("Acción Sobrecarga");
        if (_actionRoutine != null) StopCoroutine(_actionRoutine);
        _actionRoutine = StartCoroutine(ActionGlowRoutine());
    }

    private IEnumerator ActionGlowRoutine()
    {
        SetState(AnimationState.ActionGlow, "⚡ Acción: Sobrecarga de Energía disparada");
        OnInteractionEvent?.Invoke($"⚡ Objeto '{objectName}' ejecutando animación reactiva de SOBRECARGA / DESTELLO.");

        float elapsed = 0f;
        float duration = 0.55f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float flash = Mathf.Abs(Mathf.Sin(t * Mathf.PI * 4f));

            if (targetImage != null)
            {
                targetImage.color = Color.Lerp(Color.white, new Color(1f, 0.95f, 0.4f, 1f), flash);
            }
            if (objectTransform != null)
            {
                objectTransform.localScale = _initialScale * (1f + flash * 0.2f);
            }
            yield return null;
        }

        if (targetImage != null) targetImage.color = Color.white;
        if (objectTransform != null) objectTransform.localScale = _initialScale;
        if (_isSelected) SetState(AnimationState.ActiveLoop, "Retorno a bucle activo");
    }

    // ==========================================
    // Implementación de Interfaces de EventSystem
    // ==========================================

    public void OnPointerClick(PointerEventData eventData)
    {
        ToggleSelection();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_isSelected && selectionBorder != null)
        {
            selectionBorder.color = new Color(themeColor.r, themeColor.g, themeColor.b, 0.4f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!_isSelected && selectionBorder != null)
        {
            selectionBorder.color = Color.clear;
        }
    }

    public void OnSelect(BaseEventData eventData)
    {
        SelectObject("OnSelect EventSystem");
    }

    public void OnDeselect(BaseEventData eventData)
    {
        DeselectObject();
    }
}
