using UnityEngine;
using UnityEngine.Events;

public class CTRLEVENTLERİ : MonoBehaviour
{
    public UnityEvent onCtrlPressed;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.RightControl))
        {
            if (onCtrlPressed != null)
            {
                onCtrlPressed.Invoke(); // Event tetikleniyor
            }
        }
    }
}
