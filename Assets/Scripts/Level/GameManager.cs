using UnityEngine;

namespace Xmas
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public int currentLevel = 0;
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }
    }
}