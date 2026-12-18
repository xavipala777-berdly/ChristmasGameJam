using System.Collections.Generic;
using UnityEngine;

namespace Xmas
{
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance;

        [SerializeField] public List<GridData> levels = new List<GridData>();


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

    public enum TileType
    {
        Empty = 0,
        Wall = 1,
        Hazard = 2,
        Berry = 3,
        Goal = 4
    }
}