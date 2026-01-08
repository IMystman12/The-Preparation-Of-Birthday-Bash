using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BalloonMachine : MonoBehaviour
{
    public float speed = 10;
    public bool working;
    public BalloonScript balloonPre;
    public Transform door;
    public ParticleSystem particle;
    public BalloonScript balloon;
    public TaskQueen queen = new TaskQueen();
    public AudioSource source;
    public AudioClip aud_Door;
    public AudioClip aud_Working;
    public GameButton button;
    public static List<BalloonMachine> workedMachines = new List<BalloonMachine>();
    public void Work()
    {
        if (queen.isEmpty)
        {
            workedMachines.Add(this);
            particle.Play();
            queen += DoorAnimate();
            queen += Generate();
            queen += DoorAnimate();
            queen += ShowBalloon();
            queen.Initialize(this);
        }
    }
    private void OnDestroy()
    {
        workedMachines.Remove(this);
    }
    public IEnumerator DoorAnimate()
    {
        source.PlayOneShot(aud_Door);
        float t = 180;
        float delta = 0;
        while (t > 0)
        {
            delta = Time.deltaTime * speed;
            t -= delta;
            door.Rotate(0, delta, 0);
            yield return null;
        }
        queen.Next();
    }
    public IEnumerator Generate()
    {
        source.clip = aud_Working;
        source.loop = true;
        source.Play();
        yield return new WaitForSeconds(particle.main.duration);
        source.Stop();
        queen.Next();
    }
    public IEnumerator ShowBalloon()
    {
        balloon = Instantiate(balloonPre, transform.position + Vector3.up * 5, transform.rotation);
        balloon.gameObject.SetActive(true);
        balloon.Start();
        balloon.direction = Vector3.zero;
        Vector3 vector = transform.position + Vector3.up * 5 + transform.forward * -10;
        while (balloon.transform.position != vector)
        {
            balloon.transform.position = Vector3.MoveTowards(balloon.transform.position, vector, Time.deltaTime * 16);
            yield return null;
        }
        balloon.colliderBase.enabled = true;
        if (workedMachines.Count == FindObjectsOfType<BalloonMachine>().Length)
        {
            for (int i = 0; i < workedMachines.Count; i++)
            {
                workedMachines[i].button.Active = false;
            }
            workedMachines.Clear();
        }
        queen.Next();
    }
}
