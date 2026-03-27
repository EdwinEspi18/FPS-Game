using UnityEngine;

public class TargetDummy : MonoBehaviour
{
    [SerializeField] int pointValue = 10;
    [SerializeField] int hitPoints = 1;

    bool isDestroyed;

    public int PointValue => pointValue;

    public void ApplyHit(int damage)
    {
        if (!GameController.GameIsPlaying || isDestroyed || damage <= 0)
        {
            return;
        }

        hitPoints -= damage;

        if (hitPoints > 0)
        {
            return;
        }

        isDestroyed = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(pointValue);
        }

        if (GameController.Instance != null)
        {
            GameController.Instance.NotifyTargetDestroyed(this);
        }

        Destroy(gameObject);
    }
}
