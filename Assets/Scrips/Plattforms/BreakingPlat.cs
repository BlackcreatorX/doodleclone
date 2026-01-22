using NUnit.Framework;
using UnityEngine;

public class BreakingPlat : MonoBehaviour
{
    [SerializeField] private  bool isBroken = false;
   
     private void OnEnable() {
        isBroken = false;

        
    }

	void OnCollisionEnter2D(Collision2D collision)
	{
        isBroken = true;
        Destroy(gameObject);
		
	}
}
