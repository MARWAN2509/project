using UnityEngine;
using System.Collections;

public class TargetScript : MonoBehaviour {

	

	
	public bool isHit = false;

	public int health;
	public int maxHealth;


    private void Start()
    {
		health = maxHealth;
    }
    private void Update () {
		
	

		
		if (isHit == true) 
		{
			HealthDamage(1);
            
			isHit = false;
        }
	}

	public void HealthDamage(int h)
	{
		health = health - h;
        if (health <= 0)
        {
            Destroy(gameObject);

        }
    }
}