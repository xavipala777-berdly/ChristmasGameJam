using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Xmas
{


    public class TilemapLevelReader : MonoBehaviour
    {
        public static TilemapLevelReader Instance;
        public Tilemap pastTilemap;
        public Tilemap futureTilemap;
        public List<TileMapping> mappings = new List<TileMapping>();

        private Dictionary<TileBase, TileType> tileLookup; //To assign visual tiles to """Mechanical""" tiles like how they should work

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            tileLookup = new Dictionary<TileBase, TileType>();
            foreach (var m in mappings)
            {
                if (m.tile != null && !tileLookup.ContainsKey(m.tile))
                {
                    tileLookup[m.tile] = m.cellType;
                }
            }

        }

        public TileType GetCell(Vector2Int pos)
        {

            Tilemap activeMap = null;
            //Looks if we're on past of future
            if (TimeController.currentEra == TimeEra.Past)
            {
                activeMap = pastTilemap;
                Debug.Log("We're on the past");
            }
            else
            {
                activeMap = futureTilemap;
                Debug.Log("We're on the future");
            }
            
            TileBase tile = activeMap.GetTile(new Vector3Int(pos.x, pos.y, 0));

            if (tile == null) return TileType.Empty;
            if(tileLookup.TryGetValue(tile, out TileType type))
            {
                return type;
            }
            return TileType.Wall;
        }

    }
    public enum TimeEra { Past, Future }

    [Serializable]
    public struct TileMapping
    {
        public TileBase tile;
        public TileType cellType;
    }
}
