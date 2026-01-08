using UnityEngine;

public class CakeModifier : MonoBehaviour, IClickable
{
    public void Click()
    {
        source.Play();
        transform.position -= Vector3.up * 99;
        bool a = (Random.value >= 0.01f);
        if (a)
        {
            modifier.movementMultiplier = 2;
            p.Am.moveMods.Add(modifier);
        }
        else
        {
            p.stamina = 200;
        }
        queen += queen.WaitForSeconds(10);
        queen += () =>
        {
            p.Am.moveMods.Remove(modifier);
            StartCoroutine(queen.WaitForSeconds(5));
        };
        if (FindFirstObjectByType<GameControllerScript>().mode == "endless")
        {
            queen += () =>
            {
                transform.position += Vector3.up * 99;
                StartCoroutine(queen.WaitForSeconds(0));
            };
            Debug.Log("Respawn!");
        }
        queen.Initialize(this);
    }

    public void OnSighted(PlayerScript ps)
    {
        p = ps;
    }
    public PlayerScript p;
    public MovementModifier modifier = new MovementModifier(default, 0);
    public TaskQueen queen = new TaskQueen();
    public AILocationSelectorScript a;
    public static CakeModifier flg;
    public AudioSource source;
    public void OnUnSighted()
    {
    }
    // Start is called before the first frame update
    void Start()
    {
        if (!flg)
        {
            flg = this;
            for (int i = 0; i < a.newLocation.Length; i++)
            {
                Instantiate(gameObject, a.newLocation[i].position, Quaternion.identity);
            }
        }
    }
}
