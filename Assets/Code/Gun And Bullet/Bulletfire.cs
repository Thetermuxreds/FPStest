using System;
using UnityEngine;
using UnityEngine.Events;

public class Shooter : MonoBehaviour
{
    [Header("References")]
    public Transform firePoint; // mermilerin çýkacaðý nokta
    public Transform cameraTransform; // recoil uygulamak için (ör. Camera)
    public float baseBulletSpeed = 40f;

    [Header("Shot Settings")]
    public float shotCooldown = 0.12f;
    public float perShotRecoilDegrees = 1.5f; // her atýþtan sonra yukarý kayýþ (derece)
    public float recoilSmoothingTime = 0.08f; // dönüþü yumuþatmak için (lerp)

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip shootSound;

    float lastShotTime;

    // C# event: bir mermi ateþlendiðinde yayýnlanýr (bullet referansý)
    public static event Action<Bullet> ShotFired;

    // UnityEvent inspector için (ör: ses, anim baðlama)
    [Serializable] public class ShotUnityEvent : UnityEvent<Bullet> { }
    public ShotUnityEvent onShotInspector;

    Vector3 targetCameraEuler;
    Vector3 cameraEulerVelocity; // for smooth damping if desired

    void Start()
    {
        if (firePoint == null)
            firePoint = this.transform;

        if (cameraTransform != null)
            targetCameraEuler = cameraTransform.localEulerAngles;
    }

    void Update()
    {
        // Sol fare ile ateþ
        if (Input.GetMouseButton(0))
            TryShoot();

        // Camera smoothing: yukarý kayýþý yavaþça uygula
        if (cameraTransform != null)
        {
            float currentPitch = NormalizeAngle(cameraTransform.localEulerAngles.x);
            float targetPitch = NormalizeAngle(targetCameraEuler.x);
            float newPitch = Mathf.SmoothDamp(currentPitch, targetPitch, ref cameraEulerVelocity.x, recoilSmoothingTime);
            Vector3 newEuler = new Vector3(newPitch, cameraTransform.localEulerAngles.y, cameraTransform.localEulerAngles.z);
            cameraTransform.localEulerAngles = newEuler;
        }
    }

    void TryShoot()
    {
        if (Time.time < lastShotTime + shotCooldown) return;
        lastShotTime = Time.time;
        Fire();
    }

    void Fire()
    {
        // Havuzdan mermi al
        Bullet b = BulletPool.Instance.GetBullet();
        Vector3 direction = firePoint.forward;
        b.Initialize(firePoint.position, direction, baseBulletSpeed);

        // Eventler
        ShotFired?.Invoke(b);
        onShotInspector?.Invoke(b);

        // ?? Spawn olurken ses çal
        if (audioSource != null && shootSound != null)
            audioSource.PlayOneShot(shootSound);

        // Recoil: hedef kamerayý yukarý kaldýr
        if (cameraTransform != null)
        {
            float currentPitch = NormalizeAngle(cameraTransform.localEulerAngles.x);
            float newTargetPitch = currentPitch - perShotRecoilDegrees; // yukarý
            newTargetPitch = Mathf.Clamp(newTargetPitch, -89f, 89f);
            targetCameraEuler.x = newTargetPitch;
        }
    }

    float NormalizeAngle(float a)
    {
        a = (a + 180f) % 360f - 180f;
        return a;
    }
}
