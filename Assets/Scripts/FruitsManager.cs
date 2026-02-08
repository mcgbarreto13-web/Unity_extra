using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FruitsManager : MonoBehaviour
{
   public Transform fruitsSpawn;
   public List<GameObject> listOfFruit;

      #if UNITY_EDITOR
    [UnityEditor.MenuItem("Pie/FruitGarnish %f")]
    public static void FruitGarnish()
    {
        Object.FindAnyObjectByType<FruitsManager>().SpawnRandomFruit();
    }

    #endif
   private void SpawnRandomFruit()
    {
        GameObject randomFruit = listOfFruit.GetRandom();
        if(randomFruit != null)
        {
            var f = Instantiate(randomFruit, fruitsSpawn);
        }
    }

    

}
