using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Header("Mouse Sensitivity")]
    [Range(0f, 2000f)]
    public float sensitivity = 100f; // artýk inspector'dan deðiþtirilebilir

    public Transform player;

    float xRot = 0f;
    float yRot = 0f;

    void Update()
    {
        // Mouse input
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // Dikey dönüþ
        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90f, 80f);

        // Yatay dönüþ
        yRot += mouseX;

        // Apply rotation
        transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        player.rotation = Quaternion.Euler(0f, yRot, 0f);
    }
}
