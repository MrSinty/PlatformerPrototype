public interface ITimeAffectable
{
    void OnTimeScaleChanged(float newTimeScale);
}

public interface IDamageable
{
    void Die();
}