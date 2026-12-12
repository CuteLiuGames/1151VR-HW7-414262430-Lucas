using UnityEngine;

public class ItemController : MonoBehaviour
{
    public float dropSpeed = -0.03f;
    public bool isBomb = false;
    private void Update()
    {
        if(isBomb) transform.Translate(0, this.dropSpeed, 0);
        else transform.Translate(this.dropSpeed, 0, 0);

        if(transform.position.y < -1.0f)
        {
            Destroy(gameObject);
        }
    }
}
