namespace TaxiGame.Core
{
    public class BoardCell
    {
        public int Position { get; set; }
        public CellType Type { get; set; }
        public string Description { get; set; }
        public int EffectValue { get; set; }

        public BoardCell(int position, CellType type, string description = "", int effectValue = 0)
        {
            Position = position;
            Type = type;
            Description = description;
            EffectValue = effectValue;
        }

        public override string ToString()
        {
            return $"{Position}: {Type} - {Description}";
        }
    }
}