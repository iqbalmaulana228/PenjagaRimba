using System;
using System.Collections.Generic;
using UnityEngine;

namespace PenjagaRimba
{
    public class GridManager
    {
        public readonly Tile[,] Tiles = new Tile[GameConfig.Columns, GameConfig.Rows];
        static readonly Vector2Int[] Dir = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };

        public GridManager()
        {
            for (int x = 0; x < GameConfig.Columns; x++)
                for (int y = 0; y < GameConfig.Rows; y++) Tiles[x, y] = new Tile(x, y);
        }

        public bool InBounds(Vector2Int p) { return p.x >= 0 && p.y >= 0 && p.x < GameConfig.Columns && p.y < GameConfig.Rows; }
        public Tile Get(Vector2Int p) { return InBounds(p) ? Tiles[p.x, p.y] : null; }

        public IEnumerable<Tile> All() { foreach (var t in Tiles) yield return t; }

        public List<Tile> Find(Func<Tile, bool> predicate)
        {
            var list = new List<Tile>();
            foreach (var t in Tiles) if (predicate(t)) list.Add(t);
            return list;
        }

        public int Count(TileType type) { return Find(t => t.Type == type).Count; }

        public List<Tile> Neighbors(Tile tile)
        {
            var list = new List<Tile>();
            foreach (var d in Dir) { var n = Get(tile.Pos + d); if (n != null) list.Add(n); }
            return list;
        }

        public Tile RandomWhere(Func<Tile, bool> predicate, System.Random rng)
        {
            var list = Find(predicate);
            return list.Count == 0 ? null : list[rng.Next(list.Count)];
        }

        public void Reset()
        {
            foreach (var t in Tiles) { t.Type = TileType.Empty; t.Timer = 0f; t.Snared = false; }
            GameEvents.GridChanged();
        }

        /// <summary>Tunas tumbuh menjadi pohon setelah SeedlingGrowSec detik.</summary>
        public void Tick(float dt)
        {
            bool changed = false;
            foreach (var t in Tiles)
            {
                if (t.Type != TileType.Seedling) continue;
                t.Timer += dt;
                if (t.Timer >= GameConfig.SeedlingGrowSec) { t.Type = TileType.Tree; t.Timer = 0f; changed = true; }
            }
            if (changed) GameEvents.GridChanged();
        }
    }
}
