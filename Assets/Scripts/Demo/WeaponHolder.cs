using UnityEngine;

/// <summary>
/// Attach to Player. Shows weapon in hand when picked up.
/// Call ShowWeapon() when item is collected.
/// Animates a swing on Attack().
/// </summary>
public class WeaponHolder : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform handTransform; // empty child of player = "Hand" bone
    [SerializeField] private GameObject weaponPrefab; // sword prefab

    [Header("Swing")]
    [SerializeField] private float swingAngle = 60f;
    [SerializeField] private float swingSpeed = 10f;

    private GameObject weaponInstance;
    private bool hasWeapon;
    private bool isSwinging;
    private Quaternion defaultRot;
    private Quaternion swingRot;

    private void Update()
    {
        if (!hasWeapon || weaponInstance == null) return;

        // Always face camera so 2D sprite is visible
        if (Camera.main != null && weaponPrefab != null)
            weaponInstance.transform.rotation = Camera.main.transform.rotation;

        if (isSwinging)
        {
            weaponInstance.transform.localRotation = Quaternion.Slerp(
                weaponInstance.transform.localRotation, swingRot, swingSpeed * Time.deltaTime);

            if (Quaternion.Angle(weaponInstance.transform.localRotation, swingRot) < 2f)
                isSwinging = false;
        }
        else
        {
            weaponInstance.transform.localRotation = Quaternion.Slerp(
                weaponInstance.transform.localRotation, defaultRot, swingSpeed * 0.5f * Time.deltaTime);
        }
    }

    public void ShowWeapon()
    {
        if (hasWeapon) return;
        if (handTransform == null) return;

        // Build a simple sword from primitives if no prefab assigned
        if (weaponPrefab != null)
        {
            weaponInstance = Instantiate(weaponPrefab, handTransform);
        }
        else
        {
            weaponInstance = new GameObject("Sword");
            weaponInstance.transform.SetParent(handTransform);

            // Blade
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.transform.SetParent(weaponInstance.transform);
            blade.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            blade.transform.localScale = new Vector3(0.08f, 0.7f, 0.08f);
            SetColor(blade, new Color(1f, 0.85f, 0f)); // gold

            // Handle
            GameObject handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
            handle.transform.SetParent(weaponInstance.transform);
            handle.transform.localPosition = new Vector3(0f, -0.1f, 0f);
            handle.transform.localScale = new Vector3(0.06f, 0.25f, 0.06f);
            SetColor(handle, new Color(0.4f, 0.2f, 0f)); // brown

            // Guard
            GameObject guard = GameObject.CreatePrimitive(PrimitiveType.Cube);
            guard.transform.SetParent(weaponInstance.transform);
            guard.transform.localPosition = new Vector3(0f, 0.1f, 0f);
            guard.transform.localScale = new Vector3(0.3f, 0.06f, 0.06f);
            SetColor(guard, new Color(0.6f, 0.4f, 0f)); // dark gold
        }

        weaponInstance.transform.localPosition = Vector3.zero;
        weaponInstance.transform.localRotation = Quaternion.identity;
        weaponInstance.transform.localScale = Vector3.one;

        // Disable colliders
        foreach (var c in weaponInstance.GetComponentsInChildren<Collider>())
            c.enabled = false;

        defaultRot = Quaternion.identity;
        swingRot = Quaternion.Euler(swingAngle, 0f, 0f);
        hasWeapon = true;
    }

    private void SetColor(GameObject obj, Color color)
    {
        Renderer r = obj.GetComponent<Renderer>();
        if (r == null) return;
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        r.material = mat;
    }

    public void PlaySwing()
    {
        if (!hasWeapon) return;
        isSwinging = true;
    }

    public bool HasWeapon => hasWeapon;
}
