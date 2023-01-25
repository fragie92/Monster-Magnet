using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static ObjectPooler;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] GameObject _enemy;
    [SerializeField] Vector3 _spawnArea;
    [SerializeField] float _spawnTimer;
    [SerializeField] private Transform _player;  // Inspectorden player'i ata.
    [SerializeField] private Transform _parentObject; // Instantiate edlicek objeler icin inspectorden bir paren obje ata.
    private float _timer;

    public Dictionary<string, Queue<GameObject>> poolDictionary;
    public List<Pool> pools;

    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
    }

    private void Start()
    {
        poolDictionary = new Dictionary<string, Queue<GameObject>>();

        InstantiateObjectsInPools();
    }


    private void FixedUpdate()
    {
        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            SpawnFromPool("Enemy01", GenerateRandomPosition());
            _timer = _spawnTimer;
        }
    }

    private void InstantiateObjectsInPools()
    {
        foreach (Pool pool in pools)
        {
            Queue<GameObject> objectPool = new Queue<GameObject>();

            for (int i = 0; i < pool.size; i++)
            {

                GameObject obj = Instantiate(pool.prefab, _parentObject);
                obj.SetActive(false);
                objectPool.Enqueue(obj);
            }

            poolDictionary.Add(pool.tag, objectPool);
        }
    }


    private GameObject SpawnFromPool(string tag, Vector3 position)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            Debug.LogWarning("Pool with tag" + tag + "doesn't exist!");
            return null;
        }

        GameObject objectToSpawn = poolDictionary[tag].Dequeue();

        objectToSpawn.transform.position= position;
        objectToSpawn.GetComponent<EnemyManager>().SetTarget(_player); // Instanstiate edilen enemylere hangi targeta dogru hareket edecegini belirliyoruz.
        objectToSpawn.SetActive(true);

        poolDictionary[tag].Enqueue(objectToSpawn);

        return objectToSpawn;

        //Vector3 position = GenerateRandomPosition();
        //GameObject newEnemy = Instantiate(_enemy);
        //newEnemy.transform.position = position;
        //newEnemy.GetComponent<EnemyManager>().SetTarget(_player); // Instanstiate edilen enemylere hangi targeta dogru hareket edecegini belirliyoruz.
    }

    private Vector3 GenerateRandomPosition()
    {
        Vector3 position = new Vector3();

        float f = Random.value > 0.5f ? -1f : 1f;

        if(Random.value < 0.5f)
        {
            position.x = Random.Range(-_spawnArea.x, _spawnArea.x);
            position.z = _spawnArea.z * f;
        }

        else
        {
            position.x = _spawnArea.x * f;
            position.z = Random.Range(-_spawnArea.z, _spawnArea.z);
        }

        position.y = 0f;

        position += _player.position; // orijin noktasini player yapip Spawn Area'da belirledigimiz degerler dahilinde yaratiklar bizim etrafimizda spawn olur


        return position;
    }
}
