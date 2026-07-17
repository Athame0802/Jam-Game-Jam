/// <summary>피해를 받을 수 있는 플레이어와 적이 구현하는 공통 인터페이스입니다.</summary>
public interface IDamageable
{
    void TakeDamage(int damage);
}

public enum DamagePopupType
{
    Normal,
    DokkebiFire,
    Evade,
    DokkebiFireAndEvade
}

public interface IDamageableWithPopup : IDamageable
{
    void TakeDamage(int damage, DamagePopupType popupType);
}
