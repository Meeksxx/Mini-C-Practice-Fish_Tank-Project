public class Goldfish : Fish
{
    public string FavFood { get; set; }

    public Goldfish(string name, int size, string color, string favFood) : base(name, size, color)
    {
        this.FavFood = favFood;
    }

    public override string ToString()
    {
        return "\n" +
            "Type: Goldfish \n"    +
            "Name: "          + Name    + "\n" +
            "Size: "          + Size    + "\n" +
            "Color: "         + Color   + "\n" +
            "Favorite Food: " + FavFood + "\n";
    }
}
