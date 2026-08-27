public class Gato : mascota
{

    private string color;
    public Gato(int id, string nombre, int edad, string color) : base(id, nombre, edad)
    {
        this.Color = color;
    }

    public string Color { get => color; set => color = value; }
}
