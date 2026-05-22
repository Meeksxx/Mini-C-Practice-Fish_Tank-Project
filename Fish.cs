public class Fish
{
    public string Name  { get; set; } = string.Empty;
    public int    Size  { get; set; }
    public string Color { get; set; } = string.Empty;

    public Fish(string name, int size, string color)
    {
        this.Name  = name;
        this.Size  = size;
        this.Color = color;
    }

    public override string ToString()
    {
        return "Fish: " + Name + " " + Size + " " + Color;
    }
}
