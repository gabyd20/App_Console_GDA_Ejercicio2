using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using App_Console.Models; 
using App_Console.Enums;

public class GestorTareas
{
    private List<Tarea> _tareas = new List<Tarea>();

    public void Agregar(Tarea tarea)
    {
        _tareas.Add(tarea);
        Console.WriteLine("\n¡Tarea agregada con éxito!");
    }

    public void Completar(int id)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == id);
        if (tarea != null)
        {
            tarea.Completada = true;
            Console.WriteLine($"\nTarea '{tarea.Titulo}' marcada como completada.");
        }
        else
        {
            Console.WriteLine("\nError: Tarea no encontrada.");
        }
    }

    public List<Tarea> ListarPorCategoria(string categoria)
    {
        return _tareas.Where(t => t.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    public List<Tarea> ListarPorPrioridad(Prioridad prioridad)
    {
        return _tareas.Where(t => t.Prioridad == prioridad).ToList();
    }

    public List<Tarea> ObtenerVencidas()
    {
        // Se filtran solo las tareas con vencimiento usando OfType
        return _tareas.OfType<TareaConVencimiento>()
                      .Where(t => DateTime.Compare(t.FechaVencimiento, DateTime.Now) < 0 && !t.Completada)
                      .Cast<Tarea>()
                      .ToList();
    }

    public void Eliminar(int id)
    {
        var tarea = _tareas.FirstOrDefault(t => t.Id == id);
        if (tarea != null)
        {
            _tareas.Remove(tarea);
            Console.WriteLine($"\nTarea eliminada correctamente.");
        }
        else
        {
            Console.WriteLine("\nError: Tarea no encontrada.");
        }
    }

    // Muestra la lista polimórfica (demuestra el punto 5 de la rúbrica)
    public void MostrarTodas()
    {
        if (!_tareas.Any())
        {
            Console.WriteLine("\nNo hay tareas registradas.");
            return;
        }

        Console.WriteLine("\n--- LISTA DE TAREAS ---");
        foreach (var tarea in _tareas)
        {
            tarea.MostrarInfo(); // Llamado polimórfico
        }
    }

    // Exporta utilizando la interfaz IExportable
    public void ExportarTXT()
    {
        string[] lineas = _tareas.Select(t => t.Exportar()).ToArray();
        File.WriteAllLines("exportacion.txt", lineas);
        Console.WriteLine("\nTareas exportadas a 'exportacion.txt'.");
    }

    // Persistencia manual para manejar el polimorfismo sugerido
    public void GuardarEnJSON(string archivo)
    {
        try
        {
            var opciones = new JsonSerializerOptions { WriteIndented = true };
            var listaExportar = new List<object>();

            foreach (var t in _tareas)
            {
                if (t is TareaConVencimiento tv)
                    listaExportar.Add(new { TipoDiscriminador = "Vencimiento", Datos = tv });
                else
                    listaExportar.Add(new { TipoDiscriminador = "Normal", Datos = t });
            }

            string json = JsonSerializer.Serialize(listaExportar, opciones);
            File.WriteAllText(archivo, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al guardar JSON: {ex.Message}");
        }
    }

    public List<Tarea> CargarDeJSON(string archivo)
    {
        if (!File.Exists(archivo)) return _tareas;

        try
        {
            string json = File.ReadAllText(archivo);
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                _tareas.Clear();
                foreach (JsonElement elemento in doc.RootElement.EnumerateArray())
                {
                    string tipo = elemento.GetProperty("TipoDiscriminador").GetString();
                    JsonElement datos = elemento.GetProperty("Datos");

                    if (tipo == "Vencimiento")
                    {
                        var tv = JsonSerializer.Deserialize<TareaConVencimiento>(datos.GetRawText());
                        if (tv != null) _tareas.Add(tv);
                    }
                    else
                    {
                        var t = JsonSerializer.Deserialize<Tarea>(datos.GetRawText());
                        if (t != null) _tareas.Add(t);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError al cargar el archivo JSON (posible archivo corrupto): {ex.Message}");
        }
        
        return _tareas;
    }
}