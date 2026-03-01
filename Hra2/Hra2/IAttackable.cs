namespace Hra2;

public interface IAttackable
{
    int Attack(IAttackable target);
    void TakeDamage(int amount);
}