using UnityEngine;

public class SuperVirus : MonoBehaviour
{
   private bool isGameRunning = false;
   void Update()
   {
      if (isGameRunning)
      {
         return;
      }

      if (Game.IsGameRunning())
      {
         isGameRunning = true;
         StartMoving();
      }
   }
   public void StartMoving()
   {
      //Add force to virus
      Rigidbody2D RigidBody2D = gameObject.GetComponent<Rigidbody2D>();
      RigidBody2D.AddForce(new Vector2(Random.Range(-500,500),Random.Range(-500,500)));
      
   }
}
