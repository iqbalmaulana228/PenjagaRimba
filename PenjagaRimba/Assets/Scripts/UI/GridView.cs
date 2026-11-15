using UnityEngine;
using UnityEngine.UI;

namespace PenjagaRimba
{
    /// <summary>Menggambar peta petak 3 x 4 dari prefab tombol dan memindahkan ranger saat petak disentuh.</summary>
    public class GridView : MonoBehaviour
    {
        public Button TilePrefab; public Transform Container;
        public Sprite Empty, Seedling, Tree, Fire, Burnt, Orangutan, Harimau, Badak, Cenderawasih, RangerMark;
        Image[,] cells; Image[,] marks;

        void Awake()
        {
            cells = new Image[GameConfig.Columns, GameConfig.Rows];
            marks = new Image[GameConfig.Columns, GameConfig.Rows];
            for (int y = GameConfig.Rows - 1; y >= 0; y--)
                for (int x = 0; x < GameConfig.Columns; x++)
                {
                    Button b = Instantiate(TilePrefab, Container);
                    cells[x, y] = b.GetComponent<Image>();
                    marks[x, y] = b.transform.GetChild(0).GetComponent<Image>();   // anak pertama: penanda ranger
                    var pos = new Vector2Int(x, y);
                    b.onClick.AddListener(() => GameManager.I.Ranger.MoveTo(pos));
                }
        }

        void OnEnable() { GameEvents.OnGridChanged += Redraw; Redraw(); }
        void OnDisable() { GameEvents.OnGridChanged -= Redraw; }

        void Redraw()
        {
            var g = GameManager.I; if (g == null || cells == null) return;
            foreach (Tile t in g.Grid.All())
            {
                cells[t.Pos.x, t.Pos.y].sprite = SpriteFor(t);
                marks[t.Pos.x, t.Pos.y].sprite = RangerMark;
                marks[t.Pos.x, t.Pos.y].enabled = g.Ranger.Position == t.Pos;
            }
        }

        Sprite SpriteFor(Tile t)
        {
            switch (t.Type)
            {
                case TileType.Seedling: return Seedling;
                case TileType.Tree: return Tree;
                case TileType.Fire: return Fire;
                case TileType.Burnt: return Burnt;
                case TileType.Animal:
                    switch (t.Animal) { case Species.HarimauSumatra: return Harimau; case Species.BadakJawa: return Badak; case Species.Cenderawasih: return Cenderawasih; default: return Orangutan; }
                default: return Empty;
            }
        }
    }
}
