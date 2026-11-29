using System;
using System.Text;

namespace MesaPartes
{
    /// <summary>
    /// Punto de entrada principal del sistema Mesa de Partes Digital.
    /// Gestiona el menú y la interacción con el usuario.
    /// </summary>
    public static class Program
    {
        private const string RUTA = "expedientes.txt";

        public static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Permite ejecutar las pruebas automatizadas desde argumentos.
            if (args.Length > 0 &&
                string.Equals(args[0], "pruebas", StringComparison.OrdinalIgnoreCase))
            {
                Pruebas.Ejecutar();
                return;
            }

            InicializarSistema();
            EjecutarMenu();
        }

        /// <summary>
        /// Carga los expedientes almacenados al iniciar el sistema.
        /// </summary>
        private static void InicializarSistema()
        {
            int omitidas = Archivos.Cargar(RUTA);

            if (omitidas > 0)
            {
                Console.WriteLine(
                    "Aviso: se omitieron " + omitidas +
                    " línea(s) dañada(s) del archivo."
                );
            }
        }

        /// <summary>
        /// Ejecuta el menú principal hasta que el usuario decida salir.
        /// </summary>
        private static void EjecutarMenu()
        {
            int opcion;

            do
            {
                MostrarMenu();
                opcion = LeerEntero("Seleccione una opción: ");

                switch (opcion)
                {
                    case 1:
                        PedirRegistro();
                        break;

                    case 2:
                        ConsultarPorCodigo();
                        break;

                    case 3:
                        ConsultarPorDni();
                        break;

                    case 4:
                        Listar();
                        break;

                    case 5:
                        Ordenar();
                        break;

                    case 6:
                        Console.WriteLine("\nGracias por utilizar el sistema.");
                        break;

                    default:
                        Console.WriteLine("\nOpción no válida. Intente nuevamente.");
                        break;
                }

            } while (opcion != 6);
        }

        /// <summary>
        /// Muestra las opciones disponibles del sistema.
        /// </summary>
        private static void MostrarMenu()
        {
            Console.WriteLine();
            Console.WriteLine("==============================================");
            Console.WriteLine("       MESA DE PARTES DIGITAL");
            Console.WriteLine("        CONSULTORIO LOS ROSALES");
            Console.WriteLine("==============================================");
            Console.WriteLine("1. Registrar expediente");
            Console.WriteLine("2. Consultar por código");
            Console.WriteLine("3. Consultar por DNI");
            Console.WriteLine("4. Listar todos los expedientes");
            Console.WriteLine("5. Ordenar expedientes");
            Console.WriteLine("6. Salir");
            Console.WriteLine("----------------------------------------------");
        }

        /// <summary>
        /// Solicita un texto al usuario desde la consola.
        /// </summary>
        private static string LeerTexto(string mensaje)
        {
            Console.Write(mensaje);

            string texto = Console.ReadLine();

            return texto == null ? string.Empty : texto.Trim();
        }

        /// <summary>
        /// Solicita un número entero y valida que la entrada sea correcta.
        /// </summary>
        private static int LeerEntero(string mensaje)
        {
            int valor;

            while (true)
            {
                string entrada = LeerTexto(mensaje);

                if (int.TryParse(entrada, out valor))
                    return valor;

                Console.WriteLine("Error: ingrese un número entero válido.");
            }
        }

        /// <summary>
        /// Solicita los datos necesarios para registrar un expediente.
        /// </summary>
        private static void PedirRegistro()
        {
            Console.WriteLine("\n--- REGISTRO DE EXPEDIENTE ---");

            string dni = LeerTexto("DNI: ");
            string nombre = LeerTexto("Apellidos y nombres: ");
            string telefono = LeerTexto("Celular: ");

            MostrarTiposTramite();

            int tipo = LeerEntero("Seleccione el tipo de trámite: ");
            string fecha = DateTime.Now.ToString("dd/MM/yyyy");

            var resultado = Expedientes.Registrar(
                dni,
                nombre,
                telefono,
                tipo,
                fecha
            );

            if (resultado.Exito)
            {
                Archivos.Guardar(RUTA);

                Console.WriteLine("\nRegistro realizado correctamente.");
                Console.WriteLine("Código asignado: " + resultado.Mensaje);
            }
            else
            {
                Console.WriteLine("\nError al registrar: " + resultado.Mensaje);
            }
        }

        /// <summary>
        /// Muestra los tipos de trámite disponibles.
        /// </summary>
        private static void MostrarTiposTramite()
        {
            Console.WriteLine("\nTipos de trámite disponibles:");
            Console.WriteLine("1. Historia clínica nueva");
            Console.WriteLine("2. Solicitud de certificado");
            Console.WriteLine("3. Entrega de resultados");
            Console.WriteLine("4. Referencia");
        }

        /// <summary>
        /// Permite buscar un expediente utilizando su código.
        /// </summary>
        private static void ConsultarPorCodigo()
        {
            Console.WriteLine("\n--- CONSULTA POR CÓDIGO ---");

            string codigo = LeerTexto("Ingrese el código del expediente: ");

            int posicion = Expedientes.ConsultarPorCodigo(codigo);

            MostrarResultadoConsulta(posicion);
        }

        /// <summary>
        /// Permite buscar un expediente utilizando el DNI.
        /// </summary>
        private static void ConsultarPorDni()
        {
            Console.WriteLine("\n--- CONSULTA POR DNI ---");

            string dni = LeerTexto("Ingrese el DNI: ");

            int posicion = Expedientes.ConsultarPorDni(dni);

            MostrarResultadoConsulta(posicion);
        }

        /// <summary>
        /// Muestra el resultado de una consulta.
        /// </summary>
        private static void MostrarResultadoConsulta(int posicion)
        {
            if (posicion == -1)
            {
                Console.WriteLine("\nNo se encontró el expediente solicitado.");
                return;
            }

            Console.WriteLine("\n--- DATOS DEL EXPEDIENTE ---");
            Console.WriteLine(Expedientes.Formatear(posicion));
        }

        /// <summary>
        /// Muestra todos los expedientes registrados.
        /// </summary>
        private static void Listar()
        {
            Console.WriteLine("\n--- LISTADO DE EXPEDIENTES ---");

            if (Almacen.Total == 0)
            {
                Console.WriteLine("No hay expedientes registrados.");
                return;
            }

            for (int i = 0; i < Almacen.Total; i++)
            {
                Console.WriteLine(Expedientes.Formatear(i));
                Console.WriteLine("----------------------------------------------");
            }

            Console.WriteLine("Total de expedientes: " + Almacen.Total);
        }

        /// <summary>
        /// Ordena los expedientes según el código o el nombre.
        /// </summary>
        private static void Ordenar()
        {
            Console.WriteLine("\n--- ORDENAMIENTO DE EXPEDIENTES ---");
            Console.WriteLine("1. Ordenar por código");
            Console.WriteLine("2. Ordenar por nombre");

            int criterio = LeerEntero("Seleccione el criterio: ");

            if (criterio != 1 && criterio != 2)
            {
                Console.WriteLine("\nCriterio no válido.");
                return;
            }

            Expedientes.Ordenar(criterio);
            Archivos.Guardar(RUTA);

            Console.WriteLine("\nOrdenamiento realizado correctamente.");

            Listar();
        }
    }
}
