using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    public BallController ball;
    public bool isLeftGoal;

    static int leftScore;
    static int rightScore;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<BallController>() == null) return;

        // If the ball enters the left goal, the RIGHT player scored.
        if (isLeftGoal)
        {
            rightScore++;
            Debug.Log("Right scores! Score - Left: " + leftScore + "  Right: " + rightScore);
        }
        else
        {
            leftScore++;
            Debug.Log("Left scores! Score - Left: " + leftScore + "  Right: " + rightScore);
        }

        // Game over at 11
        if (leftScore >= 11 || rightScore >= 11)
        {
            if (leftScore >= 11) Debug.Log("Game Over, Left Paddle Wins");
            else Debug.Log("Game Over, Right Paddle Wins");

            leftScore = 0;
            rightScore = 0;
            Debug.Log("Score reset. Score - Left: 0  Right: 0");
        }

        // Serve toward the player who got scored on
        ball.ResetBall(towardLeftPlayer: isLeftGoal);
    }
}