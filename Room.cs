using System;
using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public bool shouldDoorClose;
    public bool doorsClosed;
    public bool playerInside;
    
    
    // przeciwnicy s¹ zliczani po ich identyfikatorze w hashsecie, bo dziêki temu mog¹ byæ zliczeni tylko raz
    private HashSet<int> enemyIDs = new HashSet<int>();
    public int enemiesInside => enemyIDs.Count;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (playerInside == true && enemiesInside > 0)
        {
            shouldDoorClose = true;
        }
        else
        {
            shouldDoorClose = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player-Main") 
        {
            // przeniesienie kamery do nowego pokoju
            CameraManager.instence.ChangeTarget(transform);
            playerInside = true;

        }
        if (other.tag == "Enemy-Main")
        {
            // zliczam liczbê przeciwników w pomieszczeniu
            enemyIDs.Add(other.gameObject.GetInstanceID());
        }

    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Enemy-Main"))
        {
            // zliczam liczbê przeciwników w pomieszczeniu
            enemyIDs.Remove(other.gameObject.GetInstanceID());
        }
        if (other.tag == "Player-Main")
        {
            playerInside = false;
        }
    }



}
