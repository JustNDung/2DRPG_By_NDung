using UnityEngine;

public class BringerOfDeathAnimationTriggers : Enemy_AnimationTriggers
{
    private Enemy_BringerOfDeath enemyBOD => GetComponentInParent<Enemy_BringerOfDeath>();
    private void Relocate() => enemyBOD.FindPosition();

    private void MakeInvisible() => enemyBOD.entityFX.MakeTransparent(true);

    private void MakeVisible() => enemyBOD.entityFX.MakeTransparent(false);
}
