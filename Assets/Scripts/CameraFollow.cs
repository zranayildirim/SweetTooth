using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // Karakterin (Player)
    public Vector3 offset = new Vector3(0, 3, -7); // Kameranın duracağı yer
    public LayerMask wallLayer; // Duvarların olduğu katman

    void LateUpdate()
    {
        if (target == null) return;

        // Kameranın olması gereken normal pozisyon
        Vector3 desiredPosition = target.position + offset;
        
        // Karakterden kameraya doğru bir ışın atıyoruz
        RaycastHit hit;
        if (Physics.Linecast(target.position, desiredPosition, out hit, wallLayer))
        {
            // Eğer duvara çarparsa, kamerayı çarpma noktasına çek (biraz pay bırak: 0.2f)
            transform.position = hit.point + hit.normal * 0.2f;
        }
        else
        {
            // Yol temizse normal yerine git
            transform.position = desiredPosition;
        }

        // Her zaman karaktere bak
        transform.LookAt(target.position);
    }
}