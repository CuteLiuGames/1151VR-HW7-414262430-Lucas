using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject goldPrefab;
    public GameObject silverPrefab;
    public GameObject bronzePrefab;
    public GameObject bombPrefab;

    float span = 1.0f;
    float delta = 0f;
    float ratio = 2;
    float ratio2 = 6;
    float bombRatio = 2;
    float speed = -0.03f;

    public bool isActive = false;

    public void setParameter (float span, float speed, float ratio, float ratio2, float bombRatio)
    {
        this.span = span;
        this.speed = speed;
        this.ratio = ratio;
        this.ratio2 = ratio2;
        this.bombRatio = bombRatio;

    }

    public void Reset()
    {
        delta = 0f;
    }
    public void SetDefault()
    {
        span = 1.5f;
        ratio = 2;
        speed = -0.05f;
        ratio2 = 6;
        bombRatio = 2;
    }

    public void SetState(bool active)
    {
        isActive = active;
    }

    // Update is called once per frame
    void Update()
    {
        if (isActive)
        {
            this.delta += Time.deltaTime;
            if (this.delta > span)
            {
                this.delta = 0;
                GameObject item;
                int dice = Random.Range(1, 11);
                int dice2 = Random.Range(1, 11);
                if (dice2 <= this.bombRatio)
                {
                    item = Instantiate(bombPrefab);
                }
                else
                {
                    if (dice <= this.ratio)
                    {
                        item = Instantiate(goldPrefab);
                    }
                    else if (dice <= this.ratio2)
                    {
                        item = Instantiate(silverPrefab);
                    }
                    else
                    {
                        item = Instantiate(bronzePrefab);
                    }
                }
                float z = Random.Range(47, 64);
                item.transform.position = new Vector3(79, 34, z);
                item.GetComponent<ItemController>().dropSpeed = speed;
            }
        }
    }
}
