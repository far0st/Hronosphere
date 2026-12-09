using UnityEngine;

public class raycast_marker : MonoBehaviour
{
    public string objectName = "Предмет";

    [HideInInspector] public bool isFlyingToHand = false;
    [HideInInspector] public Transform targetHoldPoint;

    public void TakeObject(Transform holdPoint)
    {
        
        targetHoldPoint = holdPoint;
        isFlyingToHand = true;

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }
    public void Drop()
    {
        transform.SetParent(null);

        Collider col = GetComponent<Collider>();
        if (col != null) col.enabled = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
    public void UpdateFlight()
    {
        if (isFlyingToHand && targetHoldPoint != null)
        {
            // Плавно двигаем позицию
            transform.position = Vector3.Lerp(transform.position, targetHoldPoint.position, Time.deltaTime * 15f);
            
            // Плавно поворачиваем
            transform.rotation = Quaternion.Slerp(transform.rotation, targetHoldPoint.rotation, Time.deltaTime * 15f);

            // Проверяем, долетел ли он (если расстояние меньше 0.05 метра)
            if (Vector3.Distance(transform.position, targetHoldPoint.position) < 0.05f)
            {
                // Долетел! Привязываем жестко и ВЫКЛЮЧАЕМ полет
                transform.SetParent(targetHoldPoint);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
                isFlyingToHand = false; // <--- ВОТ ЭТО ГЛАВНОЕ
            }
        }
    }
}