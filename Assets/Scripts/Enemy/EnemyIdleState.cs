using UnityEngine;

/// <summary>
/// State khi Enemy đứng yên chờ
/// </summary>
public class EnemyIdleState : EnemyState
{
    private float idleTimer = 0f;
    private float idleDuration = 2f;

    public EnemyIdleState(Enemy enemy, Animator animator) : base(enemy, animator)
    {
    }

    public override void Enter()
    {
        Debug.Log($"[{enemy.name}] Enter Idle State");
        animator.SetBool("IsRunning", false);
        animator.SetBool("IsAttacking", false);
        idleTimer = 0f;
        enemy.GetComponent<Rigidbody>().velocity = Vector3.zero;
    }

    public override void Update()
    {
        // Kiểm tra xem có phát hiện Player không
        if (enemy.IsPlayerDetected())
        {
            enemy.ChangeState(new EnemyRunState(enemy, animator));
            return;
        }

        // Idle animation
        idleTimer += Time.deltaTime;
    }

    public override void Exit()
    {
        Debug.Log($"[{enemy.name}] Exit Idle State");
    }
}
