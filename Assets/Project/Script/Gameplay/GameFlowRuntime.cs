using UnityEngine;

namespace Gameplay
{
    public class GameFlowRuntime : MonoBehaviour
    {
        private GameFlowLogic logic;

        private void Awake()
        {
            logic = new GameFlowLogic();
        }

        private async void Start()
        {
            await logic.Run();
        }
    }
}