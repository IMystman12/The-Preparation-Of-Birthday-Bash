using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameButton : MonoBehaviour, IClickable
{
    public BalloonMachine machine;
    public Basket basket;
    public TaskQueen queen = new TaskQueen();
    public MeshRenderer renderer;
    public Material on;
    public Material off;
    public AudioSource source;
    public AudioClip pressed;
    public AudioClip unpressed;
    public MaterialPropertyBlock materialPropertyBlock;
    public bool Active
    {
        set
        {
            Debug.Log(value);
            materialPropertyBlock.SetColor("_Color", value ? Color.green : Color.red);
            renderer.SetPropertyBlock(materialPropertyBlock);
            sprite.sprite = value ? onSpr : offSpr;
            active = value;
        }
        get
        {
            return active;
        }
    }
    public bool active;
    public SpriteRenderer sprite;
    public Sprite onSpr;
    public Sprite offSpr;
    private void Start()
    {
        materialPropertyBlock = new MaterialPropertyBlock();
    }
    public void Click()
    {
        if (!active)
        {
            Active = true;
            machine?.Work();
            basket?.StartCoroutine(basket.OpenCover());
        }
        if (queen.isEmpty)
        {
            queen += () =>
            {
                renderer.material = on;
                StartCoroutine(queen.WaitForAudio(source, pressed));
            };
            queen += queen.WaitForSeconds(0.25f);
            queen += () =>
            {
                source.PlayOneShot(unpressed);
                renderer.material = off;
            };
            queen.Initialize(this);
            Debug.Log("Clicked!");
        }
    }
    public void OnSighted(PlayerScript ps)
    {
    }

    public void OnUnSighted()
    {
    }
}
public class TaskQueen
{
    public delegate void TaskTemporay();
    public bool isEmpty => (bools.Count <= 0);
    [SerializeField] private MonoBehaviour machine;
    [SerializeField] private List<bool> bools = new List<bool>();
    [SerializeField] private List<TaskTemporay> temporays = new List<TaskTemporay>();
    [SerializeField] private List<IEnumerator> enumerators = new List<IEnumerator>();
    [SerializeField] private bool loop;
    [SerializeField] private int index;
    public void Initialize(MonoBehaviour behaviour)
    {
        machine = behaviour;
        Next();
    }
    public void Loop(bool val)
    {
        if (loop != val)
        {
            loop = val;
            index = 0;
        }
    }
    public void Next()
    {
        if (bools.Count > 0)
        {
            if (bools[0])
            {
                machine.StartCoroutine(enumerators[0]);
                enumerators.RemoveAt(0);
            }
            else
            {
                temporays[0].Invoke();
                temporays.RemoveAt(0);
            }
            bools.RemoveAt(0);
        }
    }
    public static TaskQueen operator +(TaskQueen queen, TaskTemporay task)
    {
        queen.bools.Add(false);
        queen.temporays.Add(task);
        return queen;
    }
    public static TaskQueen operator +(TaskQueen queen, IEnumerator task)
    {
        queen.bools.Add(true);
        queen.enumerators.Add(task);
        return queen;
    }
    public static TaskQueen operator -(TaskQueen queen, TaskTemporay task)
    {
        for (int i = 0; i < queen.temporays.Count; i++)
        {
            if (queen.temporays[i] == task)
            {
                queen.bools.RemoveAt(i);
                queen.temporays.RemoveAt(i);
                return queen;
            }
        }
        return queen;
    }
    public static TaskQueen operator -(TaskQueen queen, IEnumerator task)
    {
        for (int i = 0; i < queen.enumerators.Count; i++)
        {
            if (queen.enumerators[i] == task)
            {
                queen.bools.RemoveAt(i);
                queen.enumerators.RemoveAt(i);
                return queen;
            }
        }
        return queen;
    }
    public IEnumerator WaitForAudio(AudioSource source, AudioClip clip = null)
    {
        if (clip != null)
        {
            source.clip = clip;
        }
        source.Play();
        while (source.isPlaying || AudioListener.pause)
        {
            yield return null;
        }
        Next();
    }
    public IEnumerator WaitForSeconds(float t, bool unscaled = false)
    {
        if (unscaled)
        {
            yield return new WaitForSecondsRealtime(t);
        }
        else
        {
            yield return new WaitForSeconds(t);
        }
        Next();
    }
}