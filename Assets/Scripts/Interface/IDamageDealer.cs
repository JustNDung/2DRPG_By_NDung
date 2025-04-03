using UnityEngine;

public interface IDamageDealer 
{
    // Có thể chuyển đổi CharacterStats thành IDamageable.
    void DoDamage(CharacterStats target);
}
