using System;
using System.Text.Json.Serialization;
using App_Console.Enums; // Para que reconozca el enum Prioridad

namespace App_Console.Models 
{
    public class TareaConVencimiento : Tarea
    {
        public DateTime FechaVencimiento { get; set; }

        public int DiasRestantes
        {
            get
            {
                TimeSpan diferencia = FechaVencimiento - DateTime.Now;
                return diferencia.Days >= 0 ? diferencia.Days : 0;
            }
        }

        public TareaConVencimiento(string titulo, string descripcion, Prioridad prioridad, string categoria, DateTime fechaVencimiento) 
            : base(titulo, descripcion, prioridad, categoria) 
        {
            FechaVencimiento = fechaVencimiento;
        }

        [JsonConstructor]
        public TareaConVencimiento(int id, string titulo, string descripcion, Prioridad prioridad, string categoria, bool completada, DateTime fechaCreacion, DateTime fechaVencimiento)
            : base(id, titulo, descripcion, prioridad, categoria, completada, fechaCreacion)
        {
            FechaVencimiento = fechaVencimiento;
        }

        public override void MostrarInfo()
        {
            base.MostrarInfo();
            Console.WriteLine($"   => Vence el: {FechaVencimiento:yyyy-MM-dd} (Días restantes: {DiasRestantes})");
        }
    }
}