using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento del zorro en primera persona con CharacterController.
/// Formas de moverse (se suman):
///  - stick izquierdo del mando o WASD (Input System),
///  - mirar hacia abajo entre un ángulo mínimo y uno máximo (sin mando),
///  - en el editor, botón derecho del ratón para girar la cabeza.
/// En ordenador (app de Mac/Windows) el ratón gira la cámara libremente (Esc suelta el
/// cursor, clic lo vuelve a capturar) y la tecla V alterna primera y tercera persona.
/// La dirección siempre es hacia donde mira la cámara proyectada en el suelo.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class AvatarMovimiento : MonoBehaviour
{
    [Header("Referencias")]
    public Transform cabeza;
    public Transform camara;
    public Animator animador;
    [Tooltip("Modelo del zorro: gira con la mirada y se coloca un poco por detrás de la cámara")]
    public Transform cuerpo;
    public float retrasoCuerpo = 0.3f;

    [Header("Velocidad")]
    public float velocidad = 2.2f; // moderada para no marear
    public float multiplicadorCarrera = 1.5f;
    public float gravedad = -9.8f;

    [Header("Andar mirando al suelo")]
    public bool andarMirandoAbajo = true;
    public float anguloMinimo = 25f;
    public float anguloMaximo = 55f;

    [Header("Ratón (editor y ordenador)")]
    public float sensibilidadRaton = 0.15f;

    private Quaternion orientacionInicial;
    private bool Escritorio => !Application.isMobilePlatform;

    private CharacterController controlador;
    private float velocidadVertical;
    private float giroX;
    private float giroY;
    private bool bloqueado;

    void Awake()
    {
        controlador = GetComponent<CharacterController>();
    }

    void Start()
    {
        camara.localPosition = Vector3.zero;
        orientacionInicial = cabeza.localRotation;
        if (Escritorio && !Application.isEditor) Cursor.lockState = CursorLockMode.Locked;
    }

    void OnEnable()
    {
        EventosJuego.OnEpifania += Bloquear;
        EventosJuego.OnPersecucion += Desbloquear;
    }

    void OnDisable()
    {
        EventosJuego.OnEpifania -= Bloquear;
        EventosJuego.OnPersecucion -= Desbloquear;
    }

    void Bloquear() { bloqueado = true; }
    void Desbloquear() { bloqueado = false; }

    void Update()
    {
        GirarConRaton();

        Vector2 entrada = LeerEntrada();
        Vector3 adelante = Vector3.ProjectOnPlane(camara.forward, Vector3.up).normalized;
        Vector3 derecha = Vector3.Cross(Vector3.up, adelante);
        Vector3 direccion = adelante * entrada.y + derecha * entrada.x;

        float rapidez = velocidad * (Corriendo() ? multiplicadorCarrera : 1f);
        if (bloqueado) direccion = Vector3.zero;

        velocidadVertical = controlador.isGrounded ? -1f : velocidadVertical + gravedad * Time.deltaTime;
        Vector3 movimiento = direccion * rapidez + Vector3.up * velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);

        if (cuerpo != null && adelante.sqrMagnitude > 0.01f)
        {
            cuerpo.rotation = Quaternion.Slerp(cuerpo.rotation, Quaternion.LookRotation(adelante), 8f * Time.deltaTime);
            cuerpo.position = transform.position - cuerpo.forward * retrasoCuerpo;
        }

        if (animador != null)
        {
            animador.SetFloat("MoveSpeed", direccion.magnitude);
            animador.SetBool("Grounded", true);
        }
    }

    Vector2 LeerEntrada()
    {
        Vector2 entrada = Vector2.zero;

        if (Gamepad.current != null) entrada += Gamepad.current.leftStick.ReadValue();

        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) entrada.y += 1f;
            if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) entrada.y -= 1f;
            if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) entrada.x += 1f;
            if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) entrada.x -= 1f;
        }

        // Mirar hacia abajo: el ángulo de inclinación de la cámara respecto al horizonte
        float inclinacion = Vector3.Angle(camara.forward, Vector3.ProjectOnPlane(camara.forward, Vector3.up));
        bool mirandoAbajo = camara.forward.y < 0f && inclinacion > anguloMinimo && inclinacion < anguloMaximo;
        // Andar mirando al suelo solo tiene sentido con visor: con ratón estorba
        if (andarMirandoAbajo && Application.isMobilePlatform && mirandoAbajo) entrada.y += 1f;

        return Vector2.ClampMagnitude(entrada, 1f);
    }

    bool Corriendo()
    {
        bool mando = Gamepad.current != null && Gamepad.current.rightTrigger.isPressed;
        bool teclado = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        return mando || teclado;
    }

    void GirarConRaton()
    {
        // En el móvil la cabeza la gira Cardboard; en ordenador usamos el ratón.
        if (!Escritorio || Mouse.current == null) return;

        if (!Application.isEditor)
        {
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.None;
            else if (Mouse.current.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
        }

        bool girando = Application.isEditor
            ? Mouse.current.rightButton.isPressed
            : Cursor.lockState == CursorLockMode.Locked;
        if (!girando) return;

        Vector2 delta = Mouse.current.delta.ReadValue() * sensibilidadRaton;
        giroY += delta.x;
        giroX = Mathf.Clamp(giroX - delta.y, -80f, 80f);
        // Se suma la orientación con la que empieza la cabeza en la escena
        cabeza.localRotation = Quaternion.Euler(giroX, orientacionInicial.eulerAngles.y + giroY, 0f);
    }

    public void Teletransportar(Vector3 posicion)
    {
        controlador.enabled = false;
        transform.position = posicion;
        controlador.enabled = true;
    }

    public void AnimarRecoger()
    {
        if (animador != null) animador.SetTrigger("Pickup");
    }

    public void Saludar()
    {
        if (animador != null) animador.SetTrigger("Wave");
    }
}
