using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class FloodEventMgr : MonoBehaviour
{
    public AudioSource audioDevice;
    public AILocationSelectorScript Selector;
    public Transform Water;
    public float WaterHeight = 3;
    public Material water;
    public float UpSpeed = 10;
    public float MoveSpeed = 0.5f;
    public WhirlPool whirlPoolPre;
    public int whirlPoolCountMin = 10;
    public int whirlPoolCountMax = 20;
    public float TeleportHeight = 4;
    public float TeleportSpeed = 1;
    public List<WhirlPool> whirlpools = new List<WhirlPool>();
    public List<WhirlPool> allPools = new List<WhirlPool>();
    public WhirlPool random
    {
        get
        {
            _pool = whirlpools[Random.Range(0, whirlpools.Count)];
            whirlpools.Remove(_pool);
            return _pool;
        }
    }
    public WhirlPool _pool;
    public List<NavMeshAgent> agents = new List<NavMeshAgent>();
    public List<PlayerScript> players = new List<PlayerScript>();
    public bool active;
    // Update is called once per frame
    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.O))
        {
            StartEvent();
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            StopEvent();
        }
#endif
        if (active && allPools.Count <= 0)
        {
            SpawnWhirlPools();
        }
        water.mainTextureOffset = new Vector2(Time.time, Time.time) * MoveSpeed;
    }
    public void StartEvent()
    {
        audioDevice.Play();
        base.StartCoroutine(SpawnWaterWithWhirlPool());
    }
    public void StopEvent()
    {
        active = false;
        audioDevice.Pause();
        StopAllCoroutines();
        for (int i = 0; i < players.Count; i++)
        {
            players[i].height = TeleportHeight;
            players[i].cc.enabled = true;
        }
        for (int i = 0; i < agents.Count; i++)
        {
            agents[i].enabled = true;
        }
        for (int i = 0; i < allPools.Count; i++)
        {
            Destroy(allPools[i].gameObject);
        }
        whirlpools.Clear();
        allPools.Clear();
        base.StartCoroutine(DeSpawnWater());
    }
    public void SpawnWhirlPools()
    {
        List<Transform> list = new List<Transform>();
        list.AddRange(Selector.newLocation);
        for (int i = 0; i < Selector.newLocation.Length - UnityEngine.Random.Range(whirlPoolCountMin, whirlPoolCountMax); i++)
        {
            list.RemoveAt(UnityEngine.Random.Range(0, list.Count - 1));
        }
        for (int j = 0; j < list.Count; j++)
        {
            int val = UnityEngine.Random.Range(0, list.Count - 1);
            WhirlPool loadingPool = Instantiate(whirlPoolPre, Selector.newLocation[val].transform.position, Quaternion.identity, base.transform);
            loadingPool.mgr = this;
            whirlpools.Add(loadingPool);
            allPools.Add(loadingPool);
            list.RemoveAt(val);
        }
    }
    private IEnumerator DeSpawnWater()
    {
        while (Water.position.y > -WaterHeight)
        {
            Water.position -= Vector3.up * UpSpeed * Time.deltaTime;
            yield return null;
        }
    }
    private IEnumerator SpawnWaterWithWhirlPool()
    {
        while (Water.position.y != WaterHeight)
        {
            Water.position = Vector3.MoveTowards(Water.position, Vector3.up * WaterHeight, UpSpeed * Time.deltaTime);
            yield return null;
        }
        active = true;
    }
    public IEnumerator Teleport(NavMeshAgent subject)
    {
        agents.Add(subject);
        subject.enabled = false;
        whirlpools.Remove(_pool);
        WhirlPool poolThis = _pool;
        WhirlPool poolNext = random;
        subject.transform.position = poolThis.transform.position + Vector3.up * TeleportHeight;
        while (subject.transform.position.y > 0)
        {
            subject.transform.position -= Vector3.up * Time.deltaTime * TeleportSpeed;
            yield return null;
        }
        poolThis.maxScale = 0;
        subject.transform.position = poolNext.transform.position;
        while (subject.transform.position.y < TeleportHeight)
        {
            subject.transform.position = subject.transform.position + Vector3.up * Time.deltaTime * TeleportSpeed;
            yield return null;
        }
        poolNext.maxScale = 0;
        subject.enabled = true;
        agents.Remove(subject);
    }
    public IEnumerator Teleport(PlayerScript subject)
    {
        players.Add(subject);
        subject.cc.enabled = false;
        whirlpools.Remove(_pool);
        WhirlPool poolThis = _pool;
        WhirlPool poolNext = random;
        subject.transform.position = poolThis.transform.position + Vector3.up * TeleportHeight;
        while (subject.transform.position.y > 0)
        {
            subject.height -= Time.deltaTime * TeleportSpeed;
            yield return null;
        }
        poolThis.maxScale = 0;
        subject.transform.position = poolNext.transform.position;
        while (subject.transform.position.y < TeleportHeight)
        {
            subject.height += Time.deltaTime * TeleportSpeed;
            yield return null;
        }
        poolNext.maxScale = 0;
        subject.cc.enabled = true;
        players.Remove(subject);
    }
}
