// Last Stand: after each flag the waves stop until the player asks for the next round.
public partial class Board
{
	private bool lastStandSunDropped;

	private bool LastStandResting => boardTag.isIndestructible && boardTag.disableSummonZombie;

	/// <summary>The flag is beaten, its sun has arrived and the player may start the next round.</summary>
	internal bool CanEndLastStandRest => LastStandResting && lastStandSunDropped && GameAPP.theGameStatus == 0;

	private void BeginLastStandRestAfterFlag()
	{
		if (!boardTag.isIndestructible || theWave % 10 != 0 || theWave >= theMaxWave) return;
		boardTag.disableSummonZombie = true;
		lastStandSunDropped = false;
	}

	private void LastStandUpdate()
	{
		if (!LastStandResting || lastStandSunDropped || HasEnemyOnLawn()) return;
		lastStandSunDropped = true;
		if (theWave == 0) return; // Levels that open at rest have no flag to reward.
		const int RewardSuns = 60;
		for (int i = 0; i < RewardSuns; i++) CreateCoin.Instance.SetCoin(9, 2, 0, 1);
		InGameText.Instance?.EnableText("更多的僵尸要来了！", 3f);
	}

	private bool HasEnemyOnLawn()
	{
		foreach (var unit in zombieArray)
			if (unit != null && unit.TryGetComponent<Zombie>(out var zombie) && zombie.Alive && !zombie.isMindControlled)
				return true;
		return false;
	}

	internal void EndLastStandRest()
	{
		if (!CanEndLastStandRest) return;
		boardTag.disableSummonZombie = false;
		newZombieWaveCountDown = 3f;
	}
}
