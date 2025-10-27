using System;

namespace UAIStore.Entity
{
    public class Aplicacion
    {
        public int Id { get; set; }
        public string? Titulo { get; set; }
        public string? Descripcion { get; set; }
        public string? Desarrolladora { get; set; }
        public decimal Precio { get; set; }
        public int IdCategoria { get; set; }
        public Categoria? Categoria { get; set; }

        public Aplicacion()
        {
        }

        public Aplicacion(string? titulo, string? descripcion, string? desarrolladora, decimal precio, int idCategoria)
        {
            Titulo = titulo;
            Descripcion = descripcion;
            Desarrolladora = desarrolladora;
            Precio = precio;
            IdCategoria = idCategoria;
        }

        public Aplicacion(int id, string? titulo, string? descripcion, string? desarrolladora, decimal precio, int idCategoria) : this(titulo, descripcion, desarrolladora, precio, idCategoria)
        {
            Id = id;
        }
    }
}