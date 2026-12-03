namespace Lab6.Enemies
{
    public interface IEnemyState
    {
        void Enter();
        void Tick();
        void Exit();
    }

    public class EnemyStateMachine
    {
        private IEnemyState current;
        public void ChangeState(IEnemyState next)
        {
            if (current == next) return;
            current?.Exit();
            current = next;
            current?.Enter();
        }
        public void Tick() => current?.Tick();
    }
}
