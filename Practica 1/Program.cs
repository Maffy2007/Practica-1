class Program
{
    static void Main(string[] args)
    {
        // Declaración de variables
        int cantidadPersonas = 0;
        int edad = 0;
        string nombre;

        // Validar cantidad de personas
        while (true)
        {
            try
            {
                Console.Write("Ingrese la cantidad de personas: ");
                cantidadPersonas = int.Parse(Console.ReadLine());

                if (cantidadPersonas < 1)
                {
                    Console.WriteLine(" Debe ingresar un número mayor o igual a 1.\n");
                    continue;
                }

                break;
            }
            catch (FormatException)
            {
                Console.WriteLine(" Entrada inválida. Ingrese un número entero.\n");
            }
        }

        // CASO: SOLO UNA PERSONA
        if (cantidadPersonas == 1)
        {
            Console.Write("\nNombre: ");
            nombre = Console.ReadLine();

            while (true)
            {
                try
                {
                    Console.Write("Edad: ");
                    edad = int.Parse(Console.ReadLine());

                    if (edad < 0)
                    {
                        Console.WriteLine("La edad no puede ser negativa.\n");
                        continue;
                    }

                    break;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Entrada inválida. Ingrese un número entero.\n");
                }
            }

            if (edad >= 18)
            {
                Console.WriteLine($"\n{nombre} es mayor de edad.");
            }
            else
            {
                Console.WriteLine($"\n{nombre} es menor de edad.");
            }

        }
        else
        {
            List<string> nombres = new List<string>();
            List<int> edades = new List<int>();
            // DOS O MÁS PERSONAS
            for (int i = 0; i < cantidadPersonas; i++)
            {
                Console.WriteLine($"\nPersona #{i + 1}");

                Console.Write("Nombre: ");
                nombre = Console.ReadLine();
                nombres.Add(nombre);

                while (true)
                {
                    try
                    {
                        Console.Write("Edad: ");
                        edad = int.Parse(Console.ReadLine());

                        if (edad < 0)
                        {
                            Console.WriteLine("La edad no puede ser negativa.\n");
                            continue;
                        }

                        break;
                    }
                    catch (FormatException)
                    {
                        Console.WriteLine("Entrada inválida. Ingrese un número entero.\n");
                    }
                }

                edades.Add(edad);
            }

            // Lista personas mayores
            Console.WriteLine("\n--- Lista personas mayores ---");
            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] >= 18)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }

            // Lista personas menores
            Console.WriteLine("\n--- Lista personas menores ---");
            for (int i = 0; i < nombres.Count; i++)
            {
                if (edades[i] < 18)
                {
                    Console.WriteLine($"{nombres[i]} - {edades[i]} años");
                }
            }
        }
    }
}