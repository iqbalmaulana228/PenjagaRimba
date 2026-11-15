using UnityEngine;

namespace PenjagaRimba
{
    public class RangerController
    {
        public Vector2Int Position = new Vector2Int(1, 1);
        readonly GridManager grid;
        readonly ResourceManager resources;

        public RangerController(GridManager g, ResourceManager r) { grid = g; resources = r; }

        public bool MoveTo(Vector2Int target)
        {
            if (!grid.InBounds(target)) return false;
            Position = target;
            GameEvents.GridChanged();
            return true;
        }

        /// <summary>Menjalankan aksi pada petak yang sedang ditempati ranger.</summary>
        public ActionResult Execute(ActionType action)
        {
            Tile t = grid.Get(Position);
            switch (action)
            {
                case ActionType.Tanam:
                    if (t.Type != TileType.Empty && t.Type != TileType.Burnt) return ActionResult.PetakTidakSesuai;
                    if (!resources.TrySpendSeed()) return ActionResult.SumberDayaKurang;
                    t.Type = TileType.Seedling; t.Timer = 0f;
                    GameEvents.TreePlanted();
                    break;
                case ActionType.Padamkan:
                    if (t.Type != TileType.Fire) return ActionResult.PetakTidakSesuai;
                    if (!resources.TrySpendWater()) return ActionResult.SumberDayaKurang;
                    t.Type = TileType.Empty; t.Timer = 0f;
                    GameEvents.FireExtinguished();
                    break;
                case ActionType.Selamatkan:
                    if (t.Type != TileType.Animal) return ActionResult.PetakTidakSesuai;
                    Species species = t.Animal;
                    t.Type = TileType.Empty; t.Snared = false; t.Timer = 0f;
                    GameEvents.AnimalRescued(species);
                    break;
            }
            GameEvents.GridChanged();
            return ActionResult.Berhasil;
        }
    }
}
