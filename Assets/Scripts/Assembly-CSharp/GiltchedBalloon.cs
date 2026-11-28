using UnityEngine;

public class GiltchedBalloon : MonoBehaviour
{
    void Update()
    {
        transform.position += transform.forward * Time.deltaTime * 9;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.tag.Contains("Player") && !other.GetComponent<GiltchedBalloon>())
        {
            if (Random.Range(0, 100) == 99) Instantiate(text99, other.transform.position, other.transform.rotation).transform.localScale = other.transform.localScale;
            Destroy(other.gameObject);
            gc.learnMusic.PlayOneShot(hit, 99);
            for (int i = 0; i < 2; i++)
            {
                Instantiate(gameObject).GetComponent<GiltchedBalloon>().enabled = true;
                transform.rotation = Random.rotation;
            }
            Destroy(gameObject);
        }
    }
    public AudioClip hit;
    public GameControllerScript gc => FindFirstObjectByType<GameControllerScript>();
    public GameObject text99;
}
