using System;
using System.Text.Json.Serialization;
using App_Console.Enums;

namespace App_Console.Models
{


    public class Tarea
    {
        // Campo estático para el contador autoincremental
        private static int _contadorId = 1;

        // Propiedades encapsuladas
        public int Id { get; private set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public Prioridad Prioridad { get; set; } // Asume que el Enum Prioridad ya existe
        public string Categoria { get; set; }
        public bool Completada { get; set; }
        public DateTime FechaCreacion { get; private set; }

        // Constructor estándar
        public Tarea(string titulo, string descripcion, Prioridad prioridad, string categoria)
        {
            Id = _contadorId++;
            Titulo = titulo;
            Descripcion = descripcion;
            Prioridad = prioridad;
            Categoria = categoria;
            Completada = false;
            FechaCreacion = DateTime.Now; 
        }

        // Constructor para JSON 
        [JsonConstructor]
        public Tarea(int id, string titulo, string descripcion, Prioridad prioridad, string categoria, bool completada, DateTime fechaCreacion)
        {
            Id = id;
            Titulo = titulo;
            Descripcion = descripcion;
            Prioridad = prioridad;
            Categoria = categoria;
            Completada = completada;
            FechaCreacion = fechaCreacion;
            
            if (id >= _contadorId) _contadorId = id + 1;
        }

        // Método virtual 
        public virtual void MostrarInfo()
        {
            string estado = Completada ? "[X]" : "[ ]";
            Console.WriteLine($"{estado} ID: {Id} | {Titulo} | Prioridad: {Prioridad} | Categoría: {Categoria}");
        }

        // Implementación de IExportable
        public string Exportar()
        {
            return $"{Id}|{Titulo}|{Prioridad}|{Completada}";
        }
    }
}