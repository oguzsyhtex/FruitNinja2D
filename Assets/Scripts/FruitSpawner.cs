using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject prefab;

    public Sprite[] sprites;

    public float minX;

    public float maxY;

    public float startTime;

    private float time;

    void Start()
    {
        time = startTime;
    }




    void Update()
    {
        if (time<=0)
        {
            spawnObject();
        }
        else
        {
            time -= Time.deltaTime;
        }
    }

    private void spawnObject()
    {
        GameObject newPrefab = Instantiate(prefab);
        newPrefab.transform.position = new Vector2(Random.Range(minX,maxY),transform.position.y);

        Sprite randomSprite = sprites[Random.Range(0, sprites.Length)];
        newPrefab.GetComponent<SpriteRenderer>().sprite = randomSprite;

        time = startTime;
    }

}
