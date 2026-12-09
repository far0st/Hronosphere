using UnityEngine;

public enum WeaponSlotType {Primary, Melee}

public class WeaponData : MonoBehaviour
{
    [Header("Настройка оружия")]
    public string weaponName = "Пистолет";
    public float damage = 20f;  
    public float range = 100f; 
    public bool isAutomatic = false;
    
    [Tooltip("Слот для оружия")]
    public WeaponSlotType slotType = WeaponSlotType.Primary;

    [Tooltip("Хоткей для оружия")]
    [Range(1,9)]
    public int HotkeyNumber = 1;

    [Header("Падение урона")]
    public float maxDamageRange = 15f;     
    [Range(0f, 1f)]
    public float minDamagePercent = 0.5f;
    public float fireRate = 0.15f;

    [Header("Позиция в рук")]
    public Vector3 holdPositionOffset = Vector3.zero;
    public Vector3 holdRotationOffset = Vector3.zero;

    [Header("Патроны")]
    public int magazineSize = 12;
    public float reloadTime = 1.5f;
    public int currentAmmo = 12;

    public int maxReservAmmo = 60;
}