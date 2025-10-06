using UnityEngine;

public class RecycleBin : MonoBehaviour
{
    public int RecycledDocuments { get; private set; }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("File"))
        {
            Destroy(other.gameObject);
            RecycledDocuments++;
            print(RecycledDocuments);
        }
    }
}
