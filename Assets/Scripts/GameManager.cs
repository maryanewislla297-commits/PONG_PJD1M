using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int playerScore;
    [SerializeField] private int aiScore;
    [SerializeField] private TextMeshProUGUI playerScoreText;
    [SerializeField] private TextMeshProUGUI aiScoreText;

    public ParticleSystem collisionParticle;

    public void PlayerAddPoint()
    {
        playerScore++;
        playerScoreText.text = playerScore.ToString();

    }

    public void AIAddPoint()
    {
        aiScore++;
        aiScoreText.text = aiScore.ToString();

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        PlayerPaddle playerPaddle = collision.collider.GetComponent<PlayerPaddle>();
        if (playerPaddle)
        {
            EmitParticle(8);
        }

        IAPaddle iaPaddle = collision.collider.GetComponent<IAPaddle>();
        if (iaPaddle)
        {
            EmitParticle(10);
        }

        Wall wall = collision.collider.GetComponent<Wall>();
        if (wall)
        {
            EmitParticle(10);
        }
        
    }

    private void EmitParticle(int amout)
    {
        collisionParticle.Emit(amout);
    }
}
