using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RayShooter : MonoBehaviour
{
    private Camera cam;

    // 🔥 Префаб огненного эффекта (Particle System)
    public GameObject fireEffectPrefab;

    void Start()
    {
        cam = GetComponent<Camera>();

        // Скрываем курсор и фиксируем в центре
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // ЛКМ — выстрел
        if (Input.GetMouseButtonDown(0))
        {
            // Центр экрана
            Vector3 point = new Vector3(cam.pixelWidth / 2, cam.pixelHeight / 2, 0);
            Ray ray = cam.ScreenPointToRay(point);
            RaycastHit hit;

            // Если попали в объект
            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Hit: " + hit.transform.name);

                // Запуск корутины отображения попадания
                StartCoroutine(SphereIndicator(hit.point));
            }
        }
    }

    // 🔥 Сфера + огонь в точке попадания
    private IEnumerator SphereIndicator(Vector3 pos)
    {
        // Создаём сферу
        GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        sphere.transform.position = pos;
        sphere.transform.localScale = new Vector3(0.2f, 0.2f, 0.2f);

        // Меняем цвет сферы на огненный (по желанию)
        Renderer rend = sphere.GetComponent<Renderer>();
        if (rend != null)
        {
            rend.material.color = Color.red;
        }

        // Если назначили префаб огня
        if (fireEffectPrefab != null)
        {
            // Создаём огонь как дочерний объект
            GameObject fire = Instantiate(fireEffectPrefab, sphere.transform);
            fire.transform.localPosition = Vector3.zero;
        }

        // Ждём 1 секунду
        yield return new WaitForSeconds(1f);

        // Уничтожаем сферу вместе с дочерними объектами
        Destroy(sphere);
    }

    // Прицел в центре экрана
    void OnGUI()
    {
        int size = 12;
        float posX = cam.pixelWidth / 2 - size / 4;
        float posY = cam.pixelHeight / 2 - size / 2;

        GUI.Label(new Rect(posX, posY, size, size), "*");
    }
}
