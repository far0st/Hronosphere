using UnityEngine;
using TMPro;
public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI ammoText;
    public WeaponManager weaponManager;

    void Update()
    {
        if (weaponManager == null || ammoText == null) return;

        GameObject currentWeapon = GetCurrentWeapon();
        
        if (currentWeapon != null)
        {
            WeaponData data = currentWeapon.GetComponent<WeaponData>();

            if(data != null)
            {
                
                if (data.slotType == WeaponSlotType.Melee)
                {
                    ammoText.text = "";
                    return;
                }
                int reserveAmmo = 0;
                if(weaponManager.reserveAmmo.ContainsKey(data.weaponName))
                {
                    reserveAmmo = weaponManager.reserveAmmo[data.weaponName];
                }

                ammoText.text = data.currentAmmo + " / " + reserveAmmo;

            }
        }
        else
        {
            ammoText.text = "";
        }
    }

    GameObject GetCurrentWeapon()
    {
        foreach(Transform child in weaponManager.primarySlot)
        {
            if(child.gameObject.activeSelf) return child.gameObject;
        }
        foreach(Transform child in weaponManager.meleeSlot)
        {
            if(child.gameObject.activeSelf) return child.gameObject;
        }

        return null;
    }
}
