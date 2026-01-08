using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Basket : MonoBehaviour, IClickable
{
    public Transform privot;
    private PlayerScript player;
    public AudioSource cover;
    public AudioClip audDone;
    public bool open;
    public float floatDistance;
    public void Click()
    {
        for (int i = 0; i < player.balloon.Count; i++)
        {
            player.balloon[i].basket = this;
            player.balloon[i].tracking = false;
        }
        player.balloon.Clear();
        if (player.gc.finaleMode && open)
        {
            StartCoroutine(StuckPlayer());
        }
    }
    private IEnumerator StuckPlayer()
    {
        player.gc.disabled = true;
        player.gameObject.SetActive(false);
        player.transform.rotation = privot.rotation;
        StartCoroutine(player.KeepTheHudOff());
        Vector3 vector = transform.position + Vector3.up * 5;
        while (player.transform.position != vector)
        {
            player.transform.position = Vector3.MoveTowards(player.transform.position, vector, Time.deltaTime * 32);
            yield return null;
        }
        transform.GetChild(1).gameObject.SetActive(false);
        while (transform.position.y < 512)
        {
            player.transform.position = transform.position + Vector3.up * 5;
            transform.position += Vector3.up * Time.deltaTime * 64;
            yield return null;
        }
        RenderSettings.skybox = player.blackSky;
        while (Camera.main.farClipPlane > 0)
        {
            Camera.main.farClipPlane -= Time.deltaTime * 500;
            yield return null;
        }
        SceneManager.LoadSceneAsync("Results");
    }
    public IEnumerator OpenCover()
    {
        if (Camera.main.GetComponent<CameraScript>().oaf == 0)
        {
            Camera.main.GetComponent<CameraScript>().oaf = 1;
        }
        cover.Play();
        Vector3 vector = new Vector3(-35, 50, 205);
        while (cover.transform.position != vector)
        {
            cover.transform.position = Vector3.MoveTowards(cover.transform.position, vector, Time.deltaTime * 4);
            yield return null;
        }
        open = true;
        cover.clip = audDone;
        cover.loop = false;
        cover.Play();
        if (Camera.main.GetComponent<CameraScript>().oaf == 1)
        {
            Camera.main.GetComponent<CameraScript>().oaf = 0;
        }
    }

    public void OnSighted(PlayerScript ps)
    {
        player = ps;
    }

    public void OnUnSighted()
    {
    }
}
