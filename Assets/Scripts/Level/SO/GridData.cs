using UnityEngine;

namespace Xmas
{
    public struct TimeGridData
    {
        public TileType[] tiles;

        public TileType Get(int x, int y, int width)
        {
            return tiles[y * width + x];//Look into the matriz
        }

        public void Set(int x, int y, int width, TileType value)
        {
            tiles[y * width + x] = value;
        }
    }

    [CreateAssetMenu(fileName = "GridData", menuName = "Scriptable Objects/GridData")]
    public class GridData : ScriptableObject
    {
        public int width = 2;
        public int height = 2;
        public int startingTurns = 10;

        public int startingPosX = 0;
        public int startingPosY = 0;

        public TimeGridData pastGrid;
        public TimeGridData futureGrid;

        public bool IsInside(int x, int y)
        {
            if(x < width && x >= 0 && y < height && y >= 0) return true;
            return false;
        }

    }
}