namespace StrangerThings.Gameplay.Entities
{
	public interface IAttack 
	{
		// METHODS
		public void StartAttack(string attackName, IDamageable target);
		public void FinishAttack() { }

		public void AddAttackLock() { }
		public void RemoveAttackLock() { }
    }
}