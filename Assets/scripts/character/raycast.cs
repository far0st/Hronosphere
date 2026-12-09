using UnityEngine;
using UnityEngine.InputSystem;

public class raycast : MonoBehaviour
{
    public float RayDistance = 5f;
    public Transform cameraTransform;
    public WeaponManager weaponManager; // Ссылка на менеджер оружия
    
    private Outline currentOutline;

    void Update()
    {
        CheckForOutline();

        if (Keyboard.current != null)
        {
            // Только кнопка E (Подобрать)
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                Interact();
            }
        }
    }

    void Interact()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, RayDistance))
        {
            WeaponData wepdata = hit.collider.GetComponent<WeaponData>();

            if (wepdata != null && weaponManager != null)
            {
                weaponManager.PickUpWeapon(hit.collider.gameObject);
            }
            else
            {
                Debug.Log("eto ne oryshie");
            }
        }
    }

    void CheckForOutline()
    {
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, RayDistance))
        {
            Outline outline = hit.collider.GetComponent<Outline>();

            if (outline != null)
            {
                if (currentOutline != outline)
                {
                    if (currentOutline != null) currentOutline.enabled = false;
                    currentOutline = outline;
                    currentOutline.enabled = true;
                }
                return;
            }
        }
        if (currentOutline != null)
        {
            currentOutline.enabled = false;
            currentOutline = null;
        }
    }
}