using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ItemManager : MonoBehaviour{
    public static ItemManager instance;

    private float itemTimer;

    //List of prefabs to spawn
    public List<GameObject> prefabs;

    private int itemGenerable, clockMaxTime;
    public GameObject prefab; //placeholder
    private float nextSpawnTime, clockTime, pointsTime;
    private bool itemFalling = false;
    private Rigidbody2D itemRb;
    private GameObject spawnedItem;
    private Animator animator;
    [SerializeField] private TileBase tile;
    [SerializeField] private AudioClip clockSound;
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private Camera mainCamera;

    [SerializeField] private float minSpawnTime = 25f;
    [SerializeField] private float maxSpawnTime = 45f;

    private void Awake(){
        if (instance != null && instance != this){
            Destroy(gameObject);
        }
        else { 
            instance = this;
        }
        itemTimer = 0f;
        itemGenerable = 0;
        clockTime = 0f;
        clockMaxTime = 10;
        nextSpawnTime = Random.Range(10f, 15f);
        pointsTime = 0f;
    }

    private void Update(){
        itemTimer += Time.deltaTime;
        clockTime += Time.deltaTime;
        pointsTime += Time.deltaTime;
        SpawnTimer();
        StopItem();
    }

    private void SpawnTimer() {
        //Every 25 - 45 seconds it spawns a new item

        if (itemTimer >= nextSpawnTime) {
            itemGenerable = Random.Range(0, prefabs.Count);
            prefab = prefabs[itemGenerable];
            itemTimer = 0f;
            itemGenerable = 0;
            nextSpawnTime = Random.Range(minSpawnTime, maxSpawnTime);
            InstantiateItem();
        }
    }
    private void InstantiateItem(){
        spawnedItem = Instantiate(prefab, new Vector3(0f, 9, 0), Quaternion.identity);
        animator = spawnedItem.GetComponent<Animator>();
        itemFalling = true;
        ItemGoDown(spawnedItem);
    }
    private void ItemGoDown(GameObject item) {
        itemRb = item.GetComponent<Rigidbody2D>();
        itemRb.velocity = new Vector2(0, -5f);

    }


    private void StopItem() {
        if (itemFalling && spawnedItem != null) {
            if (spawnedItem.transform.position.y <= 0.1f) {
                itemRb.velocity = Vector2.zero;
                spawnedItem.transform.position = new Vector2(spawnedItem.transform.position.x, 0);
                itemFalling = false;
                if (spawnedItem.CompareTag("Bomb"))
                {
                    Explode();
                }
                else if (spawnedItem.CompareTag("FastClock"))
                {
                    Clock();
                    StartCoroutine(ClockStepDelay(0.6f, clockMaxTime));
                }
                else if (spawnedItem.CompareTag("FreezeClock"))
                {
                    Clock();
                    StartCoroutine(ClockStepDelay(2f, clockMaxTime));
                }
                else if (spawnedItem.CompareTag("PointMultiPlayer"))
                {
                    augmentPoints();
                }
                else if (spawnedItem.CompareTag("CameraRotation"))
                {
                    //rotateCam();
                }
                else if (spawnedItem.CompareTag("BombBlocks")) {
                    BombBlocks();
                }

            }
        }
    }

    private void BombBlocks() {
        animator.SetBool("explode", true);
        StartCoroutine(DelayBombBlocks(6f));
    }

    private IEnumerator DelayBombBlocks(float delay){
        yield return new WaitForSeconds(delay);
        Destroy(this.spawnedItem);
        Vector3 worldPos = spawnedItem.transform.position;
        Vector3Int centerPos = Board.instance.tilemap.WorldToCell(worldPos);

        // Dibuja 3x3 tiles alrededor del centro
        for (int dx = -1; dx <= 1; dx++)
        {
            for (int dy = -1; dy <= 1; dy++)
            {
                Vector3Int tilePos = new Vector3Int(centerPos.x + dx, centerPos.y + dy, 0);
                Board.instance.tilemap.SetTile(tilePos, tile);
            }
        }

        AudioSource.PlayClipAtPoint(explosionSound, worldPos);
        
    }
    private void Explode() {   
        //Animation
        animator.SetBool("explode", true);
        StartCoroutine(DelayExplosion(3f));   
    }

    //Coroutine delay explosion
    private IEnumerator DelayExplosion(float delay) { 
        yield return new WaitForSeconds(delay);
        Destroy(this.spawnedItem);
        Board.instance.tilemap.ClearAllTiles();
    }

    //Delay of 3s for the clock animation
    private void Clock() {
        //animation
        animator.SetBool("ClockOn", true);
        StartCoroutine(DelayTime(3f));
    }

    //Coroutine delay clockanimation
    private IEnumerator DelayTime(float delay) {
        yield return new WaitForSeconds(delay);
        Destroy(this.spawnedItem);
    }

    //Makes the piece slower or faster
    private IEnumerator ClockStepDelay(float multiplier, float duration) { 
        Piece piece = Board.instance.activePiece;
        piece.SpeedMultiplier = multiplier;
        yield return new WaitForSeconds(duration);
        piece.SpeedMultiplier = 1f;
    }

    private IEnumerator delayPoints(float duration) {
        Board.instance.multiplier = 2;
        yield return new WaitForSeconds(duration);
        Board.instance.multiplier = 1;
    }
    private void augmentPoints() {
        Destroy(this.spawnedItem);
        StartCoroutine(delayPoints(15f));
    }
    
}
