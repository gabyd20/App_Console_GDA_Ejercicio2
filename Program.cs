using App_Console.Models; 
using App_Console.Enums;

GestorTareas gestor = new GestorTareas();
        string archivoJson = "tareas.json";
        
        // 1. Cargar persistencia al iniciar
        gestor.CargarDeJSON(archivoJson);

        bool ejecutando = true;
        while (ejecutando)
        {
            Console.WriteLine("\n=== GESTOR DE TAREAS ===");
            Console.WriteLine("1. Agregar tarea");
            Console.WriteLine("2. Listar todas");
            Console.WriteLine("3. Listar por categoría");
            Console.WriteLine("4. Listar por prioridad");
            Console.WriteLine("5. Marcar como completada");
            Console.WriteLine("6. Mostrar tareas vencidas");
            Console.WriteLine("7. Eliminar tarea");
            Console.WriteLine("8. Exportar a TXT (Formato IExportable)");
            Console.WriteLine("9. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    Console.Write("Título: ");
                    string titulo = Console.ReadLine();
                    Console.Write("Descripción: ");
                    string desc = Console.ReadLine();
                    Console.Write("Categoría (Ej: Trabajo, Hogar): ");
                    string cat = Console.ReadLine();
                    Console.Write("Prioridad (0=Baja, 1=Media, 2=Alta, 3=Critica): ");
                    Enum.TryParse(Console.ReadLine(), out Prioridad prio);

                    Console.Write("¿Tiene fecha de vencimiento? (S/N): ");
                    if (Console.ReadLine().Trim().ToUpper() == "S")
                    {
                        Console.Write("Ingrese fecha (YYYY-MM-DD): ");
                        if (DateTime.TryParse(Console.ReadLine(), out DateTime fecha))
                        {
                            gestor.Agregar(new TareaConVencimiento(titulo, desc, prio, cat, fecha));
                        }
                        else
                        {
                            Console.WriteLine("\nFormato de fecha inválido. Tarea no creada.");
                        }
                    }
                    else
                    {
                        gestor.Agregar(new Tarea(titulo, desc, prio, cat));
                    }
                    break;
                case "2":
                    gestor.MostrarTodas();
                    break;
                case "3":
                    Console.Write("Ingrese la categoría a buscar: ");
                    var porCat = gestor.ListarPorCategoria(Console.ReadLine());
                    if(!porCat.Any()) Console.WriteLine("\nNo se encontraron tareas.");
                    porCat.ForEach(t => t.MostrarInfo());
                    break;
                case "4":
                    Console.Write("Prioridad a buscar (0=Baja, 1=Media, 2=Alta, 3=Critica): ");
                    if (Enum.TryParse(Console.ReadLine(), out Prioridad pBusqueda))
                    {
                        var porPrio = gestor.ListarPorPrioridad(pBusqueda);
                        if(!porPrio.Any()) Console.WriteLine("\nNo se encontraron tareas.");
                        porPrio.ForEach(t => t.MostrarInfo());
                    }
                    break;
                case "5":
                    Console.Write("ID de la tarea a completar: ");
                    if (int.TryParse(Console.ReadLine(), out int idComp)) gestor.Completar(idComp);
                    break;
                case "6":
                    var vencidas = gestor.ObtenerVencidas();
                    Console.WriteLine("\n--- TAREAS VENCIDAS ---");
                    if(!vencidas.Any()) Console.WriteLine("No hay tareas vencidas.");
                    vencidas.ForEach(t => t.MostrarInfo());
                    break;
                case "7":
                    Console.Write("ID de la tarea a eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out int idElim)) gestor.Eliminar(idElim);
                    break;
                case "8":
                    gestor.ExportarTXT(); // Exporta usando el formato de IExportable 
                    break;
                case "9":
                    // 2. Guardar automáticamente en JSON al salir
                    gestor.GuardarEnJSON(archivoJson);
                    Console.WriteLine("\nCambios guardados. ¡Hasta luego!");
                    ejecutando = false;
                    break;
                default:
                    Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                    break;
            }
        }