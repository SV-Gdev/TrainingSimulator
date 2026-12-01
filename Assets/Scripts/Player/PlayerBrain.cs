using System.Collections;
using UnityEngine;

public class PlayerBrain : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private KeyCode reloadKey = KeyCode.R;
    [SerializeField] private KeyCode useKey = KeyCode.Mouse0;

    [Header("Animation")]
    [Tooltip("Leave empty to find the Animator on this object or its children.")]
    [SerializeField] private Animator animator;
    [Tooltip("How fast an action layer (e.g. reload) fades in and out.")]
    [SerializeField] private float layerBlendSpeed = 10f;

    private WeaponProperties currentWeapon;
    private Coroutine layerRoutine;
    private int activeLayer = -1;
    private float savedLayerWeight;
    private string lastTrigger;

    public WeaponProperties CurrentWeapon => currentWeapon;
    public bool HasWeapon => currentWeapon != null;

    private void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (animator == null)
            Debug.LogWarning("[PlayerBrain] No Animator found on this object or its children.");
    }

    private void OnEnable()
    {
        GameEvents.OnCurrentWeaponChanged += HandleCurrentWeaponChanged;
        GameEvents.OnPlayerAnimationRequested += HandleAnimationRequested;
    }

    private void OnDisable()
    {
        GameEvents.OnCurrentWeaponChanged -= HandleCurrentWeaponChanged;
        GameEvents.OnPlayerAnimationRequested -= HandleAnimationRequested;
        StopLayerRoutine();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || currentWeapon == null) return;

        if (Input.GetKeyDown(reloadKey))
            GameEvents.WeaponActionRequested(currentWeapon, WeaponAction.Reload);

        if (Input.GetKeyDown(useKey))
            GameEvents.WeaponActionRequested(currentWeapon, WeaponAction.Use);
    }

    private void HandleCurrentWeaponChanged(WeaponProperties weapon)
    {
        StopLayerRoutine();
        if (animator != null && !string.IsNullOrEmpty(lastTrigger))
            animator.ResetTrigger(lastTrigger);
        lastTrigger = null;

        currentWeapon = weapon;
    }

    private void HandleAnimationRequested(string trigger, int layer, float duration)
    {
        if (animator == null || string.IsNullOrEmpty(trigger)) return;

        if (!HasParameter(trigger))
        {
            Debug.LogWarning($"[PlayerBrain] The Animator on '{animator.gameObject.name}' has no parameter called '{trigger}'.");
            return;
        }

        lastTrigger = trigger;
        animator.SetTrigger(trigger);

        if (layer > 0 && layer < animator.layerCount && duration > 0f)
        {
            StopLayerRoutine();
            layerRoutine = StartCoroutine(LayerRoutine(layer, duration));
        }
    }

    private bool HasParameter(string name)
    {
        foreach (AnimatorControllerParameter p in animator.parameters)
            if (p.name == name) return true;
        return false;
    }

    private IEnumerator LayerRoutine(int layer, float duration)
    {
        activeLayer = layer;
        savedLayerWeight = animator.GetLayerWeight(layer);

        float w = savedLayerWeight;
        while (w < 0.99f)
        {
            w = Mathf.MoveTowards(w, 1f, layerBlendSpeed * Time.deltaTime);
            animator.SetLayerWeight(layer, w);
            yield return null;
        }
        animator.SetLayerWeight(layer, 1f);

        yield return new WaitForSeconds(duration);

        while (w > savedLayerWeight + 0.01f)
        {
            w = Mathf.MoveTowards(w, savedLayerWeight, layerBlendSpeed * Time.deltaTime);
            animator.SetLayerWeight(layer, w);
            yield return null;
        }
        animator.SetLayerWeight(layer, savedLayerWeight);

        activeLayer = -1;
        layerRoutine = null;
    }

    private void StopLayerRoutine()
    {
        if (layerRoutine != null)
        {
            StopCoroutine(layerRoutine);
            layerRoutine = null;
        }

        if (animator != null && activeLayer >= 0)
            animator.SetLayerWeight(activeLayer, savedLayerWeight);

        activeLayer = -1;
    }
}