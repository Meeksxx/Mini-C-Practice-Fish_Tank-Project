public class Salmon : Fish
{
    public string RiverOfOrigin { get; set; }

    public Salmon(string name, int size, string color, string riverOfOrigin) : base(name, size, color)
    {
        this.RiverOfOrigin = riverOfOrigin;
    }

    public override string ToString()
    {
        return "\n" +
            "Type: Salmon \n"          +
            "Name: "            + Name          + "\n" +
            "Size: "            + Size          + "\n" +
            "Color: "           + Color         + "\n" +
            "River of origin: " + RiverOfOrigin + "\n";
    }
}
