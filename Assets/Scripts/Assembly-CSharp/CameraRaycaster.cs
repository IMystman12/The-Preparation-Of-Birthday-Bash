using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRaycaster : MonoBehaviour
{
    public LayerMask clickableLayers;
    private RaycastHit hit;
    private IClickable clickable;
    public PlayerScript player;
    public bool flg;
    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * 10);
        if (Physics.Raycast(transform.position, transform.forward, out hit, 10, clickableLayers) && hit.transform.GetComponent<IClickable>() != null)
        {
            flg = true;
            if (clickable != hit.transform.GetComponent<IClickable>())
            {
                clickable?.OnUnSighted();
                hit.transform.GetComponent<IClickable>().OnSighted(player);
            }
            clickable = hit.transform.GetComponent<IClickable>();
            if (Input.GetKey(KeyCode.Mouse0) && Time.timeScale != 0)
            {
                clickable?.Click();
            }
            Debug.DrawRay(transform.position, transform.forward * 10, Color.red);
        }
        else
        {
            clickable?.OnUnSighted();
            clickable = null;
            flg = false;
        }
    }
}
interface IClickable
{
    void OnSighted(PlayerScript ps);
    void Click();
    void OnUnSighted();
}
