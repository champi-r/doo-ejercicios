using System;

namespace Ejercicio5
{
    class Program
    {
        static void Main(string[] args)
        {
 
            MaquinaVirtual[] maquinas = new MaquinaVirtual[4];

            maquinas[0] = new DeProceso("Servidor-1", "1.0", "Windows", "BaseClientes_Raw");
            maquinas[1] = new DeProceso("Servidor-2", "1.5", "Linux", "Ventas_Sucursal");
            maquinas[2] = new DeAplicacion("App-Ventas", "2.0", "Ubuntu", "PHP", "PHP 8", "192.168.0.10/db_ventas");
            maquinas[3] = new DeAplicacion("App-Mobile", "3.2", "Debian", "Java", "JDK 17", "192.168.0.25/db_api");

            Console.WriteLine("INICIANDO PROCESO DE LEVANTADO");
            Console.WriteLine("");

            for (int i = 0; i < maquinas.Length; i++)
            {
                maquinas[i].Levantar();
                Console.WriteLine("---------------------------------------------");
            }

            Console.WriteLine("");
            Console.WriteLine("Presione Enter para bajar las instancias...");
            Console.ReadLine();

            Console.WriteLine("BAJANDO INSTANCIAS....");

            // Recorremos para apagar
            foreach (var maquina in maquinas)
            {
                maquina.Bajar();
            }

            Console.WriteLine("Fin del programa.");
            Console.ReadLine();
        }
    }

    class MaquinaVirtual
    {
        public string nombre;
        public string version;
        public string sistemaOperativo;
        public int estado; // 0 es down, 1 es up

        public MaquinaVirtual(string nom, string ver, string so)
        {
            nombre = nom;
            version = ver;
            sistemaOperativo = so;
            estado = 0;
        }

        public virtual void Levantar()
        {
            estado = 1;
            Console.WriteLine("La maquina " + nombre + " esta Up (1).");
        }

        public void Bajar()
        {
            estado = 0;
            Console.WriteLine("Bajando " + nombre + "... Estado: 0 (down).");
        }
    }

    class DeProceso : MaquinaVirtual
    {
        public string datosOrigen;
        public string datosFin;

        public DeProceso(string nom, string ver, string so, string origen) : base(nom, ver, so)
        {
            datosOrigen = origen;
        }

        public override void Levantar()
        {
            Console.WriteLine("Iniciando instancia de Proceso: " + nombre);

            if (datosOrigen != "" && datosFin != "")
            {
                estado = 1;
                Console.WriteLine("Instancia levantada correctamente (Estado 1 - Up).");
                Console.WriteLine("Posee acceso a datos de origen almacenados: " + datosOrigen);
                Console.WriteLine("Posee acceso a datos de fin almacenados: " + datosFin);
            }
            else
            {
                Console.WriteLine("Error al acceder a los datos.");
            }
        }
    }

    class DeAplicacion : MaquinaVirtual
    {
        public string lenguaje;
        public string versionLenguaje;
        public string baseDatos;

        public DeAplicacion(string nom, string ver, string so, string len, string verLen, string bd) : base(nom, ver, so)
        {
            lenguaje = len;
            versionLenguaje = verLen;
            baseDatos = bd;
        }

        public override void Levantar()
        {
            Console.WriteLine("Iniciando instancia de Aplicacion: " + nombre);
            estado = 1;
            Console.WriteLine("Instancia levantada correctamente (Estado 1 - Up).");
            Console.WriteLine("Se instalo el lenguaje: " + lenguaje + " en la version: " + versionLenguaje);
            Console.WriteLine("Posee acceso a la base de datos: " + baseDatos);
        }
    }
}