using UnityEngine;

public class PlayerModifier : MonoBehaviour
{
    public CapsuleCollider capsuleCollider;
    public PlayerController controller;

    void Start()
    {
        // Event'e abone ol
        controller.onCtrlPressed.AddListener(hizartýis);
    }

    void hizartýis()
    {
        if (capsuleCollider != null && controller != null)
        {
            capsuleCollider.height = 0.1f;
            capsuleCollider.radius = 0.1f;
            capsuleCollider.center = Vector3.zero;
            controller.speed = 10f;
        }
    }
}
