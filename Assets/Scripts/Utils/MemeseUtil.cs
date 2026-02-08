using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using DG.Tweening;
//using UnityEditor

public static class MemeseUtil 
{
   
    public static T GetRandom<T>(this List<T> list)
    {
        if(list == null)
        {
            return default (T);
        }
        int randomIndex = Random.Range(0, list.Count);
        return list[randomIndex];
    }

    public static T GetRandomButNotSame<T>(this List<T> list, T unique)
    {
        if(list.Count == 1)
            return unique;

        int RandomIndex = Random.Range(0, list.Count);
        return list[RandomIndex];
    }
    
}
