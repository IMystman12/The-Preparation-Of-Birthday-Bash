using UnityEngine;

public class WaterFountain : MonoBehaviour, IClickable
{
    [SerializeField] private AudioSource audMan;
    [SerializeField] private PlayerScript ps;
    public void Click()
    {
        audMan.Play();
        ps.stamina = ps.maxStamina;
    }

    public void OnSighted(PlayerScript ps) => this.ps = ps;

    public void OnUnSighted()
    {
    }
}
