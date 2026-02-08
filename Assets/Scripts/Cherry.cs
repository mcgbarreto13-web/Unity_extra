using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cherry : MonoBehaviour
{
    public GameObject cherryPrefab;
   public int sweetness = 10;
   public int redness = 10;

   public int Taste
    {
        get{return sweetness*redness;}
    }

    public void CreateCherry()
    {
        var c = Instantiate(cherryPrefab);
        c.transform.position = Vector3.zero;
    }

  
}
