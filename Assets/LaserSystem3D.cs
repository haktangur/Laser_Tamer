using System.Collections.Generic;
using UnityEngine;

public class LaserSystem3D : MonoBehaviour
{
    public int maxReflections = 5;
    public float maxLaserDistance = 50f;
    public LayerMask raycastLayers; // Müfettişten (Inspector) Mirror ve Target seçeceğiz

    private LineRenderer lineRenderer;
    private List<Vector3> laserPoints;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        laserPoints = new List<Vector3>();
    }

    void Update()
    {
        DrawLaser3D();
    }

    void DrawLaser3D()
    {
        laserPoints.Clear();
        laserPoints.Add(transform.position); // Lazerin çıkış noktası

        Vector3 currentPosition = transform.position;
        Vector3 currentDirection = transform.forward; // 3D'de objenin ÖNÜNE (Mavi ok yönü) doğru ateş et

        for (int i = 0; i < maxReflections; i++)
        {
            // 3D RAYCAST kullanıyoruz (Physics2D yerine Physics)
            RaycastHit hit;
            
            if (Physics.Raycast(currentPosition, currentDirection, out hit, maxLaserDistance, raycastLayers))
            {
                laserPoints.Add(hit.point); // Çarpışma noktasını kaydet

                // Aynaya mı çarptık?
                if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Mirror"))
                {
                    // 3D yansıma yönü hesaplama
                    currentDirection = Vector3.Reflect(currentDirection, hit.normal);
                    // İç içe girmeyi önlemek için bir sonraki ışını çarptığı yüzeyin biraz önünden başlat
                    currentPosition = hit.point + currentDirection * 0.01f;
                }
                // Hedefe mi çarptık?
                else if (hit.transform.gameObject.layer == LayerMask.NameToLayer("Target"))
                {
                    Debug.Log("BULMACA ÇÖZÜLDÜ! HEDEF VURULDU.");
    
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.LevelCompleted();
                    }
    
                    break;
                }
                else
                {
                    break;
                }
            }
            else
            {
                // Hiçbir şeye çarpmazsa sonsuza (menzil kadar) düz gitsin
                laserPoints.Add(currentPosition + currentDirection * maxLaserDistance);
                break;
            }
        }

        // Çizgiyi güncelle
        lineRenderer.positionCount = laserPoints.Count;
        lineRenderer.SetPositions(laserPoints.ToArray());
    }
}