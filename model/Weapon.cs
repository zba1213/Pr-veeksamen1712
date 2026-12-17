namespace prøveeksamennnn1.model
{
    public class Weapon
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public int Damage { get; set; }
        public int Range { get; set; }

        public override string ToString()
        {
            return $"{Id}: {Name}, Damage: {Damage}, Range: {Range}";
        }
    }
}
