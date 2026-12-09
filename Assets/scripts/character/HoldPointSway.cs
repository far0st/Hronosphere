using UnityEngine;
using UnityEngine.InputSystem;

public class HoldPointSway : MonoBehaviour
{
    [Header("Sway Settings")]
    public float swayAmount = 0.02f; // Насколько сильно качается (в метрах)
    public float swaySpeed = 8f;     // Скорость покачивания

    private Vector3 initialPosition;
    private float timer = 0f;

    void Start()
    {
        // Запоминаем, где пустышка стояла изначально
        initialPosition = transform.localPosition;
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // Проверяем, двигается ли игрок (нажимает W или S)
        bool isMoving = Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed;

        if (isMoving)
        {
            // Если двигается — качаем по синусоиде
            timer += Time.deltaTime * swaySpeed;
            
            // Mathf.Sin(timer) дает значения от -1 до 1.
            // Умножаем на swayAmount, чтобы получить смещение в метрах.
            float offsetY = Mathf.Sin(timer) * swayAmount;
            
            // Применяем позицию
            transform.localPosition = initialPosition + new Vector3(0, offsetY, 0);
        }
        else
        {
            // Если стоит на месте — плавно возвращаем пустышку в исходную точку
            timer = 0f;
            transform.localPosition = Vector3.Lerp(transform.localPosition, initialPosition, Time.deltaTime * 10f);
        }
    }
}