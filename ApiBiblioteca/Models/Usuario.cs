namespace ApiBiblioteca.Models
{
    public partial class Usuario
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Apellido { get; set; }
        public int? Edad {  get; set; }
        public string? Telefono { get; set; }
    }
}
