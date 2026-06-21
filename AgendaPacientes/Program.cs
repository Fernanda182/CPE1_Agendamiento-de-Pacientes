using System;

class Paciente
{
    public string Cedula;
    public string Nombre;
    public int Edad;
    public string Telefono;

    public Paciente(string cedula, string nombre, int edad, string telefono)
    {
        Cedula = cedula;
        Nombre = nombre;
        Edad = edad;
        Telefono = telefono;
    }
}

class Turno
{
    public Paciente Paciente;
    public string Especialidad;
    public string Fecha;
    public string Hora;
    public string Estado;

    public Turno(Paciente paciente, string especialidad, string fecha, string hora)
    {
        Paciente = paciente;
        Especialidad = especialidad;
        Fecha = fecha;
        Hora = hora;
        Estado = "Activo";
    }
}

class Program
{
    static Paciente[] pacientes = new Paciente[50];
    static Turno[] turnos = new Turno[50];

    static int totalPacientes = 0;
    static int totalTurnos = 0;

    static string[,] horarios = {
        { "08:00", "09:00", "10:00" },
        { "11:00", "14:00", "15:00" }
    };

    static void Main()
    {
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("======================================");
            Console.WriteLine(" SISTEMA DE TURNOS - CLÍNICA MEDISALUD");
            Console.WriteLine("======================================");
            Console.WriteLine("1. Registrar paciente");
            Console.WriteLine("2. Agendar turno");
            Console.WriteLine("3. Consultar turno por cédula");
            Console.WriteLine("4. Listar turnos");
            Console.WriteLine("5. Cancelar turno");
            Console.WriteLine("6. Reporte general");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                opcion = 0;
            }

            switch (opcion)
            {
                case 1:
                    RegistrarPaciente();
                    break;
                case 2:
                    AgendarTurno();
                    break;
                case 3:
                    ConsultarTurno();
                    break;
                case 4:
                    ListarTurnos();
                    break;
                case 5:
                    CancelarTurno();
                    break;
                case 6:
                    ReporteGeneral();
                    break;
                case 7:
                    Console.WriteLine("Gracias por usar el sistema.");
                    break;
                default:
                    Console.WriteLine("Opción inválida.");
                    break;
            }

            Console.WriteLine("\nPresione una tecla para continuar...");
            Console.ReadKey();

        } while (opcion != 7);
    }

    static void RegistrarPaciente()
    {
        if (totalPacientes >= pacientes.Length)
        {
            Console.WriteLine("No se pueden registrar más pacientes.");
            return;
        }

        Console.WriteLine("\n--- REGISTRO DE PACIENTE ---");
        Console.Write("Cédula: ");
        string cedula = Console.ReadLine();

        if (BuscarPaciente(cedula) != null)
        {
            Console.WriteLine("Ya existe un paciente con esa cédula.");
            return;
        }

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Edad: ");
        int edad;
        while (!int.TryParse(Console.ReadLine(), out edad) || edad <= 0)
        {
            Console.Write("Edad inválida. Ingrese nuevamente: ");
        }

        Console.Write("Teléfono: ");
        string telefono = Console.ReadLine();

        pacientes[totalPacientes] = new Paciente(cedula, nombre, edad, telefono);
        totalPacientes++;

        Console.WriteLine("Paciente registrado correctamente.");
    }

    static void AgendarTurno()
    {
        if (totalTurnos >= turnos.Length)
        {
            Console.WriteLine("No se pueden registrar más turnos.");
            return;
        }

        Console.WriteLine("\n--- AGENDAR TURNO ---");
        Console.Write("Ingrese cédula del paciente: ");
        string cedula = Console.ReadLine();

        Paciente paciente = BuscarPaciente(cedula);

        if (paciente == null)
        {
            Console.WriteLine("Paciente no encontrado. Primero debe registrarlo.");
            return;
        }

        Console.Write("Especialidad médica: ");
        string especialidad = Console.ReadLine();

        Console.Write("Fecha del turno (dd/mm/aaaa): ");
        string fecha = Console.ReadLine();

        Console.WriteLine("\nHorarios disponibles:");
        MostrarMatrizHorarios();

        Console.Write("Seleccione hora: ");
        string hora = Console.ReadLine();

        turnos[totalTurnos] = new Turno(paciente, especialidad, fecha, hora);
        totalTurnos++;

        Console.WriteLine("Turno agendado correctamente.");
    }

    static void ConsultarTurno()
    {
        Console.WriteLine("\n--- CONSULTAR TURNO ---");
        Console.Write("Ingrese cédula: ");
        string cedula = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < totalTurnos; i++)
        {
            if (turnos[i].Paciente.Cedula == cedula)
            {
                MostrarTurno(turnos[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No existen turnos para esa cédula.");
        }
    }

    static void ListarTurnos()
    {
        Console.WriteLine("\n--- LISTA DE TURNOS ---");

        if (totalTurnos == 0)
        {
            Console.WriteLine("No hay turnos registrados.");
            return;
        }

        for (int i = 0; i < totalTurnos; i++)
        {
            Console.WriteLine($"\nTurno #{i + 1}");
            MostrarTurno(turnos[i]);
        }
    }

    static void CancelarTurno()
    {
        Console.WriteLine("\n--- CANCELAR TURNO ---");
        Console.Write("Ingrese cédula: ");
        string cedula = Console.ReadLine();

        bool encontrado = false;

        for (int i = 0; i < totalTurnos; i++)
        {
            if (turnos[i].Paciente.Cedula == cedula && turnos[i].Estado == "Activo")
            {
                turnos[i].Estado = "Cancelado";
                Console.WriteLine("Turno cancelado correctamente.");
                encontrado = true;
                break;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontró un turno activo para esa cédula.");
        }
    }

    static void ReporteGeneral()
    {
        int activos = 0;
        int cancelados = 0;

        for (int i = 0; i < totalTurnos; i++)
        {
            if (turnos[i].Estado == "Activo")
                activos++;
            else
                cancelados++;
        }

        Console.WriteLine("\n--- REPORTE GENERAL ---");
        Console.WriteLine($"Pacientes registrados: {totalPacientes}");
        Console.WriteLine($"Turnos registrados: {totalTurnos}");
        Console.WriteLine($"Turnos activos: {activos}");
        Console.WriteLine($"Turnos cancelados: {cancelados}");
    }

    static Paciente BuscarPaciente(string cedula)
    {
        for (int i = 0; i < totalPacientes; i++)
        {
            if (pacientes[i].Cedula == cedula)
            {
                return pacientes[i];
            }
        }

        return null;
    }

    static void MostrarTurno(Turno turno)
    {
        Console.WriteLine($"Paciente: {turno.Paciente.Nombre}");
        Console.WriteLine($"Cédula: {turno.Paciente.Cedula}");
        Console.WriteLine($"Edad: {turno.Paciente.Edad}");
        Console.WriteLine($"Teléfono: {turno.Paciente.Telefono}");
        Console.WriteLine($"Especialidad: {turno.Especialidad}");
        Console.WriteLine($"Fecha: {turno.Fecha}");
        Console.WriteLine($"Hora: {turno.Hora}");
        Console.WriteLine($"Estado: {turno.Estado}");
    }

    static void MostrarMatrizHorarios()
    {
        for (int i = 0; i < horarios.GetLength(0); i++)
        {
            for (int j = 0; j < horarios.GetLength(1); j++)
            {
                Console.Write(horarios[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }
}