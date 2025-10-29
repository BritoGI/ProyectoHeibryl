namespace ProyectoHeibryl
{
    public class Concesionaria
    {
        //Acuerdate que esto es un constructor que inicializa las propiedades de la clase cuando se instancia la clase para crear el objeto
        public Concesionaria(string Nombre, string Rif)
        {
            this.Nombre = Nombre;
            this.Rif = Rif;
            Carro = new List<Carro>();
        }

        public string Nombre { get; set; }
        public string Rif { get; set; }
        public List<Carro> Carro { get; set; }

        public void GetInfoConcesionaria()
        {
            Console.WriteLine("Concesionaria: " + Nombre + " Rif: " + Rif);
        }
    }
}
