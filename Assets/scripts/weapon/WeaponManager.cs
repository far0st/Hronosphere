using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.UI;
public class WeaponManager : MonoBehaviour
{
    [Header("Слоты для оружия")]
    public Transform primarySlot;
    public Transform meleeSlot;

    private GameObject[] primaryWeapons = new GameObject[9];
    private GameObject[] meleeWeapons = new GameObject[9];
    
    private int activePrimaryIndex = -1;
    private int activeMeleeIndex = -1;

    public Dictionary<string, int> reserveAmmo = new Dictionary<string, int>();
    public Image reloadCircleUI;
    void Update()
    {
        if (Keyboard.current == null) return;

        if(Keyboard.current.digit1Key.wasPressedThisFrame) TryEquip(0);
        if(Keyboard.current.digit2Key.wasPressedThisFrame) TryEquip(1);
        if(Keyboard.current.digit3Key.wasPressedThisFrame) TryEquip(2);
        if(Keyboard.current.digit4Key.wasPressedThisFrame) TryEquip(3);
        if(Keyboard.current.digit5Key.wasPressedThisFrame) TryEquip(4);
    }

    public void PickUpWeapon(GameObject weapon)
    {
        WeaponData data = weapon.GetComponent<WeaponData>();
        if(data == null) return;

        int weaponLayer = LayerMask.NameToLayer("Weapon");
        int index = data.HotkeyNumber - 1;

        if (data.slotType == WeaponSlotType.Primary)
        {
            if (primaryWeapons[index] != null) Destroy(primaryWeapons[index]);

            primaryWeapons[index] = weapon;
            SetupWeapon(weapon, primarySlot, data, weaponLayer);

            activePrimaryIndex = index;
            activeMeleeIndex = -1;
            UpdateHands();
            Weapon wScript = weapon.GetComponent<Weapon>();
            if (wScript != null) wScript.reloadCircle = reloadCircleUI;
        }
        else if (data.slotType == WeaponSlotType.Melee)
        {
            if (meleeWeapons[index] != null) Destroy(meleeWeapons[index]);

            meleeWeapons[index] = weapon;
            SetupWeapon(weapon, meleeSlot, data, weaponLayer);

            activeMeleeIndex = index;
            activePrimaryIndex = -1;
            UpdateHands();
        }
    }
    
    void TryEquip(int index)
    {
        if (primaryWeapons[index] != null)
        {
            activePrimaryIndex = index;
            activeMeleeIndex = -1;
            UpdateHands();
            return;
        }

        if (meleeWeapons[index] != null)
        {
            activeMeleeIndex = index;
            activePrimaryIndex = -1;
            UpdateHands();
        }
    }

    void UpdateHands()
    {
        // 1. ПРИНУДИТЕЛЬНО ПРЯЧЕМ КРУГ ПЕРЕЗАРЯДКИ (это решает проблему)
        if (reloadCircleUI != null)
        {
            reloadCircleUI.fillAmount = 0f;
            reloadCircleUI.gameObject.SetActive(false);
        }

        // 2. Отменяем перезарядку у активного оружия (для подстраховки)
        if (activePrimaryIndex != -1 && primaryWeapons[activePrimaryIndex] != null)
        {
            Weapon w = primaryWeapons[activePrimaryIndex].GetComponent<Weapon>();
            if (w != null) w.CancelReload();
        }
        if (activeMeleeIndex != -1 && meleeWeapons[activeMeleeIndex] != null)
        {
            Weapon w = meleeWeapons[activeMeleeIndex].GetComponent<Weapon>();
            if (w != null) w.CancelReload();
        }

        // 3. Выключаем ВСЁ оружие
        for (int i = 0; i < primaryWeapons.Length; i++)
        {
            if (primaryWeapons[i] != null) primaryWeapons[i].SetActive(false);
        }
        for (int i = 0; i < meleeWeapons.Length; i++)
        {
            if (meleeWeapons[i] != null) meleeWeapons[i].SetActive(false);
        }

        // 4. Включаем и привязываем основное оружие (если активно)
        if (activePrimaryIndex != -1 && primaryWeapons[activePrimaryIndex] != null)
        {
            primaryWeapons[activePrimaryIndex].transform.SetParent(primarySlot);
            primaryWeapons[activePrimaryIndex].SetActive(true);
        }
        
        // 5. Включаем и привязываем ближний бой (если активен)
        if(activeMeleeIndex != -1 && meleeWeapons[activeMeleeIndex] != null)
        {
            meleeWeapons[activeMeleeIndex].transform.SetParent(meleeSlot);
            meleeWeapons[activeMeleeIndex].SetActive(true);
        }
    }

    void SetupWeapon(GameObject weapon, Transform slot, WeaponData data, int newLayer)
    {
        weapon.transform.SetParent(slot);
        weapon.transform.localPosition = data.holdPositionOffset;
        weapon.transform.localRotation = Quaternion.Euler(data.holdRotationOffset);

        if(weapon.GetComponent<Collider>()) weapon.GetComponent<Collider>().enabled = false;
        if(weapon.GetComponent<Rigidbody>()) weapon.GetComponent<Rigidbody>().isKinematic = true;

        SetLayerRecursively(weapon, newLayer);
    }

    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    public void AddAmmo(string weaponName, int amount)
    {
        if (reserveAmmo.ContainsKey(weaponName))
        {
            reserveAmmo[weaponName] += amount;
        }
    }
}