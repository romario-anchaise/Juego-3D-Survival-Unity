using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(100)]
public sealed class ClearingEscape : MonoBehaviour
{
    public PlayerController3D player;
    public PlayerInventory inventory;
    public NavMeshAgent watcher;
    public Transform gate;
    enum ScreenState { Title, Playing, Escaped, Caught }
    enum WatchState { Observing, Retreating, Hidden, Alert, Pursuit }
    ScreenState screen;
    WatchState state;
    [SerializeField] Animator watcherAnimator;
    [SerializeField] GameObject watcherVisual;
    [SerializeField] Transform observationTree;
    [SerializeField] Transform retreatTree;
    [SerializeField] Transform house;
    static readonly int MoveSpeed = Animator.StringToHash("MoveSpeed");
    Camera view;
    Vector3 cover;
    NavMeshPath retreatPath;
    Vector3 lastPursuitDestination;
    bool hasPursuitDestination;
    const float PursuitRepathDistance = .45f;
    float nextDecision, alertTime, lastSeen;
    float watchedSince = -1;
    bool opened;
    const float RetreatSpeed = 1.8f;
    const float PursuitSpeed = 3.3f;
    Transform hinge;
    float opening;

    void Start()
    {
        Vector3 observationPoint = observationTree != null && house != null
            ? BesideTree(observationTree, house.position, 1.15f, .58f)
            : watcher.transform.position;
        if (NavMesh.SamplePosition(observationPoint, out var spawn, 2f, watcher.areaMask))
        {
            watcher.transform.position = spawn.position;
            watcher.enabled = true;
        }
        if (!watcher.isOnNavMesh)
            Debug.LogError("El Vigilante no pudo entrar al NavMesh.", watcher);
        cover = retreatTree != null && house != null
            ? BesideTree(retreatTree, house.position, 1.4f, .35f)
            : Vector3.Lerp(watcher.transform.position, gate.position, .6f);
        retreatPath = new NavMeshPath();
        view = Camera.main;
        if (house != null) Face(house.position, 1);
        if (watcherAnimator != null) watcherAnimator.fireEvents = false;
        hinge = new GameObject("Bisagra").transform;
        hinge.SetParent(gate, false);
        hinge.localPosition = Vector3.left * 2;
        for (int i = gate.childCount - 1; i >= 0; i--)
        {
            Transform child = gate.GetChild(i);
            if (child.name == "Travesano") child.SetParent(hinge, true);
        }
        Present(ScreenState.Title);
    }

    void Present(ScreenState value)
    {
        screen = value;
        bool playing = screen == ScreenState.Playing;
        Time.timeScale = playing ? 1 : 0;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    void Update()
    {
        if (screen != ScreenState.Playing) return;
        Vector3 offset = gate.InverseTransformPoint(player.transform.position);
        if (!opened && offset.sqrMagnitude < 12 && Cursor.lockState == CursorLockMode.Locked &&
            !BedroomWarningNote.InputConsumedThisFrame && inventory.HasWorkshopTool &&
            inventory.HasFlashlight && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            opened = true;
        if (opened)
        {
            opening = Mathf.MoveTowards(opening, 92, Time.deltaTime * 85);
            hinge.localRotation = Quaternion.Euler(0, opening, 0);
            if (opening >= 85 && Mathf.Abs(offset.x) < 2 && Mathf.Abs(offset.z) < 2)
            {
                Present(ScreenState.Escaped);
                return;
            }
        }
        if (!watcher.enabled || !watcher.isOnNavMesh) return;
        if (watcherAnimator != null && watcherAnimator.isActiveAndEnabled)
            watcherAnimator.SetFloat(MoveSpeed, watcher.velocity.magnitude, .12f, Time.deltaTime);

        if (Time.time < nextDecision) return;
        nextDecision = Time.time + .25f;
        UpdateWatcher(player.transform.position);
    }

    static Vector3 BesideTree(Transform tree, Vector3 reference, float depth, float side)
    {
        Vector3 away = Vector3.ProjectOnPlane(tree.position - reference, Vector3.up).normalized;
        return tree.position + away * depth + Vector3.Cross(Vector3.up, away) * side;
    }

    void UpdateWatcher(Vector3 target)
    {
        float distance = Vector3.Distance(target, watcher.transform.position);
        bool exitAttempt = opened || (inventory.HasFlashlight && inventory.HasWorkshopTool &&
            (gate.position - target).sqrMagnitude < 14f * 14f);
        if (state == WatchState.Hidden)
        {
            if (exitAttempt && distance < 21 && !InPlayerView()) BeginAlert();
            return;
        }

        if (state == WatchState.Observing)
        {
            if (LookingAtWatcher())
            {
                if (watchedSince < 0) watchedSince = Time.time;
                if (Time.time - watchedSince >= .3f)
                {
                    HideWatcher();
                    if (NavMesh.SamplePosition(cover, out var refuge, 3f, watcher.areaMask))
                        watcher.Warp(refuge.position);
                    return;
                }
            }
            else watchedSince = -1;

            if (exitAttempt && (opened || distance < 19)) BeginAlert();
            else if (distance < 7 && RetreatTo(cover)) state = WatchState.Retreating;
            else if (distance < 24) Face(target, .35f);
            return;
        }

        if (state == WatchState.Retreating)
        {
            if (exitAttempt && (opened || distance < 17)) BeginAlert();
            else if (!watcher.pathPending && watcher.remainingDistance <= watcher.stoppingDistance)
            {
                if (!InPlayerView())
                {
                    HideWatcher();
                }
                else if (distance < 6)
                {
                    Vector3 away = Vector3.ProjectOnPlane(watcher.transform.position - target, Vector3.up).normalized;
                    RetreatTo(watcher.transform.position + away * 6);
                }
            }
            return;
        }

        if (state == WatchState.Alert)
        {
            Face(target, .55f);
            if (Time.time >= alertTime)
            {
                RequestPursuitPath(target);
                state = WatchState.Pursuit;
            }
            return;
        }

        bool visible = distance < 19 && !Physics.Linecast(watcher.transform.position + Vector3.up * 1.45f,
            target + Vector3.up * 1.4f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        if (visible && distance < 1.45f) { Present(ScreenState.Caught); return; }
        if (visible)
        {
            lastSeen = Time.time;
            RequestPursuitPath(target);
        }
        else if (Time.time - lastSeen > 4 && RetreatTo(cover)) state = WatchState.Retreating;
    }

    void RequestPursuitPath(Vector3 target)
    {
        if (watcher.pathPending) return;
        if (hasPursuitDestination
            && watcher.pathStatus == NavMeshPathStatus.PathComplete
            && (target - lastPursuitDestination).sqrMagnitude
                < PursuitRepathDistance * PursuitRepathDistance)
            return;

        hasPursuitDestination = watcher.SetDestination(target);
        if (hasPursuitDestination) lastPursuitDestination = target;
    }

    void HideWatcher()
    {
        watcher.ResetPath();
        if (watcherVisual != null) watcherVisual.SetActive(false);
        state = WatchState.Hidden;
    }

    bool LookingAtWatcher()
    {
        if (view == null) return false;
        Vector3 target = watcher.transform.position + Vector3.up * 1.25f;
        Vector3 offset = target - view.transform.position;
        return offset.sqrMagnitude < 32f * 32f &&
            Vector3.Dot(view.transform.forward, offset.normalized) > .992f &&
            (IsPointVisible(1.45f) || IsPointVisible(1f));
    }

    void BeginAlert()
    {
        hasPursuitDestination = false;
        if (watcherVisual != null) watcherVisual.SetActive(true);
        watcher.ResetPath();
        watcher.speed = PursuitSpeed;
        alertTime = Time.time + .65f;
        lastSeen = alertTime;
        state = WatchState.Alert;
    }

    bool RetreatTo(Vector3 destination)
    {
        if (!NavMesh.SamplePosition(destination, out var hit, 3f, watcher.areaMask)) return false;
        if (!watcher.CalculatePath(hit.position, retreatPath) || retreatPath.status != NavMeshPathStatus.PathComplete)
            return false;
        watcher.speed = RetreatSpeed;
        return watcher.SetPath(retreatPath);
    }

    bool InPlayerView()
    {
        if (view == null) return true;
        return IsPointVisible(1.45f) || IsPointVisible(.65f);
    }

    bool IsPointVisible(float height)
    {
        Vector3 point = watcher.transform.position + Vector3.up * height;
        Vector3 screenPoint = view.WorldToViewportPoint(point);
        return screenPoint.z > 0 && screenPoint.x > 0 && screenPoint.x < 1 &&
            screenPoint.y > 0 && screenPoint.y < 1 &&
            !Physics.Linecast(view.transform.position, point, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    void Face(Vector3 target, float blend)
    {
        var direction = Vector3.ProjectOnPlane(target - watcher.transform.position, Vector3.up);
        if (direction.sqrMagnitude > .01f)
            watcher.transform.rotation = Quaternion.Slerp(watcher.transform.rotation, Quaternion.LookRotation(direction), blend);
    }

    void OnGUI()
    {
        if (screen == ScreenState.Playing)
        {
            if (!opened && (gate.position - player.transform.position).sqrMagnitude < 12)
                GUI.Box(new Rect(Screen.width / 2 - 165, Screen.height * .76f, 330, 30),
                    inventory.HasWorkshopTool && inventory.HasFlashlight ? "[E] Liberar el port\u00F3n" : "Necesitas una linterna y una llave inglesa.");
            return;
        }
        var panel = new Rect((Screen.width - 420) / 2, (Screen.height - 146) / 2, 420, 146);
        GUILayout.BeginArea(panel, GUI.skin.window);
        GUILayout.Label(screen == ScreenState.Title ? "EL BOSQUE TE LLAMA" : screen == ScreenState.Caught ? "TE ENCONTR\u00D3" : "HAS ESCAPADO");
        GUILayout.Space(8);
        GUILayout.Label(screen == ScreenState.Title ? "Sigue el sendero. Deja el bosque como lo encontraste." :
            screen == ScreenState.Caught ? "Los pasos se detuvieron detr\u00E1s de ti." : "El \u00FAltimo farol se apaga a tus espaldas.");
        GUILayout.FlexibleSpace();
        if (GUILayout.Button(screen == ScreenState.Title ? "Entrar al caser\u00EDo" : "Volver a empezar", GUILayout.Height(36)))
        {
            if (screen == ScreenState.Title) Present(ScreenState.Playing);
            else { Time.timeScale = 1; SceneManager.LoadScene(gameObject.scene.buildIndex); }
        }
        GUILayout.EndArea();
    }

    void OnDestroy() { Time.timeScale = 1; }
}
