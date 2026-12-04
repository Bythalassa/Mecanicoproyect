public interface IDamageable
{        //ADD KNOCKBACKs
    void TakeDamage(int damage)
    {
    } 
}

public interface IInteractable
{
    void Interact();
}

public interface ICollectable
{
    void Collect();
}

public interface ISlowdownable
{
    void Slowdown();
}

public interface IBreakWall
{
    void AttackWall();


}