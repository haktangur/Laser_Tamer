using UnityEngine;
using UnityEngine.InputSystem; // Yeni sistemi koda dahil ettik

public class MirrorController : MonoBehaviour
{
    [Header("Döndürme Ayarları")]
    public float rotationSpeed = 15f; 

    private bool isDragging = false;
    private float previousMouseX;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    void Update()
    {
        // Yeni sistemde mouse sol tık kontrolü
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            // Mouse'un tıkladığı yerden ileri doğru bir ışın gönderiyoruz
            Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;

            // Eğer bu ışın bizim ayna objemize çarparsa sürüklemeyi başlat
            if (Physics.Raycast(ray, out hit))
            {
                if (hit.transform == transform)
                {
                    isDragging = true;
                    previousMouseX = Mouse.current.position.ReadValue().x;
                }
            }
        }

        // Tıklamayı bıraktığında sürüklemeyi bitir
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        // Sürükleme işlemi aktifse döndür
        if (isDragging)
        {
            float currentMouseX = Mouse.current.position.ReadValue().x;
            float mouseDeltaX = currentMouseX - previousMouseX;

            // Aynayı Y ekseninde döndür
            transform.Rotate(Vector3.up, -mouseDeltaX * rotationSpeed * Time.deltaTime);

            previousMouseX = currentMouseX;
        }
    }
}