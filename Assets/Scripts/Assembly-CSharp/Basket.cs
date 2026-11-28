using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Basket : MonoBehaviour, IClickable
{
    public Transform pivot, camPivot, testPivot;
    [SerializeField] private PlayerScript player;
    public AudioSource cover;
    public AudioClip audDone;
    public bool open, flying;
    public float floatDistance;

    public void Click()
    {
        for (int i = 0; i < player.balloon.Count; i++)
        {
            player.balloon[i].basket = this;
            player.balloon[i].tracking = false;
            player.balloon[i].transform.SetParent(pivot, true);
        }
        player.balloon.Clear();
        if (player.gc.finaleMode && open && !flying)
        {
            flying = true;
            StartCoroutine(StuckPlayer());
        }
    }
    private IEnumerator StuckPlayer()
    {
        pivot.gameObject.SetActive(false);
        player.gameObject.SetActive(false);
        StartCoroutine(player.KeepTheHudOff());

        var cam = player.gc.camera.GetComponent<CameraScript>();
        cam.fullControl = true;

        while (cam.transform.position != camPivot.transform.position || cam.transform.rotation != camPivot.transform.rotation)
        {
            cam.transform.position = Vector3.MoveTowards(cam.transform.position, camPivot.transform.position, Time.deltaTime * 5);
            cam.transform.rotation = Quaternion.RotateTowards(cam.transform.rotation, camPivot.transform.rotation, Time.deltaTime * 25);
            yield return null;
        }
        cam.transform.SetParent(camPivot);
        yield return null;

        float v = 0;
        while (transform.position.y < 128)
        {
            v = Mathf.MoveTowards(v, 32, Time.deltaTime);
            transform.position += Vector3.up * Time.deltaTime * v;
            yield return null;
        }
        SceneManager.LoadSceneAsync("Results");
    }
    public IEnumerator OpenCover()
    {
        var cam = Camera.main.GetComponent<CameraScript>();
        bool flag = cam.oaf == 0;
        if (flag) cam.oaf = 1;

        Vector3 vector = new Vector3(-35, 50, 205);
        while (cover.transform.position != vector)
        {
            if (!cover.isPlaying && !AudioListener.pause) cover.PlayOneShot(cover.clip, float.PositiveInfinity);
            cover.transform.position = Vector3.MoveTowards(cover.transform.position, vector, Time.deltaTime * 4);
            yield return null;
        }
        open = true;
        cover.PlayOneShot(audDone, float.PositiveInfinity);

        if (flag) cam.oaf = 0;
    }

    public void OnSighted(PlayerScript ps)
    {
    }

    public void OnUnSighted()
    {
    }
}
