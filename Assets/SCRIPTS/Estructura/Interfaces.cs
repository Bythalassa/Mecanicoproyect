public interface IDamageable
{        //ADD KNOCKBACKs
    void TakeDamage()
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