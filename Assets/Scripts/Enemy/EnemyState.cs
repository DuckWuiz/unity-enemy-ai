using UnityEngine;

/// <summary>
/// Base class cho tất cả các state của Enemy
/// </summary>
public abstract class EnemyState
{
    protected Enemy enemy;
    protected Animator animator;

    public EnemyState(Enemy enemy, Animator animator)
    {
        this.enemy = enemy;
        this.animator = animator;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}
