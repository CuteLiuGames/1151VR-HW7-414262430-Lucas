using UnityEngine;

public class BasketController : MonoBehaviour
{
    AudioSource audio;
    public AudioClip appleSE;
    public AudioClip bombSE;
    GameObject director;

    GameObject itemGeneratorActive;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
        audio = GetComponent<AudioSource>();
        director = GameObject.Find("GameDirector");
        itemGeneratorActive = GameObject.Find("ItemGenerator");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (itemGeneratorActive.GetComponent<ItemGenerator>().isActive)
        {
            if (other.CompareTag("GoldCoin"))
            {
                audio.PlayOneShot(this.appleSE);
                Debug.Log("+1000");
                this.director.GetComponent<GameDirector>().GetGold();
            }
            else if (other.CompareTag("SilverCoin"))
            {
                audio.PlayOneShot(this.appleSE);
                Debug.Log("+100");
                this.director.GetComponent<GameDirector>().GetSilver();
            }
            else if (other.CompareTag("BronzeCoin"))
            {
                audio.PlayOneShot(this.appleSE);
                Debug.Log("+10");
                this.director.GetComponent<GameDirector>().GetBronze();
            }
            else if (other.CompareTag("Bomb"))
            {
                audio.PlayOneShot(this.bombSE);
                Debug.Log("Ouch!");
                this.director.GetComponent<GameDirector>().GetBomb();
            }
        }
        Destroy(other.gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        if(itemGeneratorActive.GetComponent<ItemGenerator>().isActive) transform.Translate(Input.GetAxis("Horizontal") * -0.25f, 0, 0);

        if (transform.position.z < 47) transform.position = new Vector3(transform.position.x, transform.position.y, 47);
        else if (transform.position.z > 64) transform.position = new Vector3(transform.position.x, transform.position.y, 64);
    }
}
