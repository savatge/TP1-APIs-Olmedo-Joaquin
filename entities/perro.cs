public class Perro : mascota
{

    private string raza;
    public Perro(int id, string nombre, int edad, string raza) : base(id, nombre, edad)
    {
        this.raza = raza;
    }

    public string Raza { get => raza; set => raza = value; }
}
