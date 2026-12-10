using UnityEngine;

public class Wall : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

   private void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Ball")
        {
            if(CompareTag("AiWall"))
            {
                gameManager.PlayerAddPoint();
            }

            if (CompareTag("PlayerWall"))
            {
                gameManager.AIAddPoint();
            }

            other.gameObject.GetComponent<Ball>().ResetBall();

        }
       
    }

    
}
