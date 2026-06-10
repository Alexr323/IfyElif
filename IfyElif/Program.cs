using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("===== MENU DE EJERCICIOS =====");
        Console.WriteLine("1. Control de acceso por edad");
        Console.WriteLine("2. Sistema de calificaciones");
        Console.WriteLine("3. Numero par o impar");
        Console.WriteLine("4. Cajero automatico");
        Console.WriteLine("5. Clasificador de temperatura");
        Console.WriteLine("6. Dias de la semana");
        Console.WriteLine("7. Calculadora basica");
        Console.WriteLine("8. Roles de sistema");
        Console.WriteLine("9. Dispensador de bebidas");
        Console.WriteLine("10. Estaciones del año");
        Console.Write("\nSeleccione una opcion: ");

        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                Ejercicio1();
                break;

            case 2:
                Ejercicio2();
                break;

            case 3:
                Ejercicio3();
                break;

            case 4:
                Ejercicio4();
                break;

            case 5:
                Ejercicio5();
                break;

            case 6:
                Ejercicio6();
                break;

            case 7:
                Ejercicio7();
                break;

            case 8:
                Ejercicio8();
                break;

            case 9:
                Ejercicio9();
                break;

            case 10:
                Ejercicio10();
                break;

            default:
                Console.WriteLine("Opcion no valida.");
                break;
        }

        Console.WriteLine("\nPresione una tecla para salir...");
        Console.ReadKey();
    }

    // 1
    static void Ejercicio1()
    {
        Console.Write("Ingrese su edad: ");
        int edad = int.Parse(Console.ReadLine());

        if (edad >= 18)
            Console.WriteLine("Bienvenido. Acceso permitido.");
        else
            Console.WriteLine("Acceso denegado. Debe ser mayor de edad.");
    }

    // 2
    static void Ejercicio2()
    {
        Console.Write("Ingrese la calificacion: ");
        double nota = double.Parse(Console.ReadLine());

        if (nota >= 60)
            Console.WriteLine("Aprobado");
        else
            Console.WriteLine("Reprobado");
    }

    // 3
    static void Ejercicio3()
    {
        Console.Write("Ingrese un numero entero: ");
        int numero = int.Parse(Console.ReadLine());

        if (numero % 2 == 0)
            Console.WriteLine("Numero Par");
        else
            Console.WriteLine("Numero Impar");
    }

    // 4
    static void Ejercicio4()
    {
        Console.Write("Ingrese saldo disponible: ");
        double saldo = double.Parse(Console.ReadLine());

        Console.Write("Ingrese monto a retirar: ");
        double retiro = double.Parse(Console.ReadLine());

        if (saldo >= retiro)
        {
            saldo -= retiro;
            Console.WriteLine("Retiro exitoso.");
            Console.WriteLine("Saldo restante: " + saldo);
        }
        else
        {
            Console.WriteLine("Fondos insuficientes.");
        }
    }

    // 5
    static void Ejercicio5()
    {
        Console.Write("Ingrese temperatura en °C: ");
        double temp = double.Parse(Console.ReadLine());

        if (temp < 15)
            Console.WriteLine("Clima Frio");
        else if (temp <= 28)
            Console.WriteLine("Clima Templado");
        else
            Console.WriteLine("Clima Calido");
    }

    // 6
    static void Ejercicio6()
    {
        Console.Write("Ingrese un numero del 1 al 7: ");
        int dia = int.Parse(Console.ReadLine());

        switch (dia)
        {
            case 1: Console.WriteLine("Lunes"); break;
            case 2: Console.WriteLine("Martes"); break;
            case 3: Console.WriteLine("Miercoles"); break;
            case 4: Console.WriteLine("Jueves"); break;
            case 5: Console.WriteLine("Viernes"); break;
            case 6: Console.WriteLine("Sabado"); break;
            case 7: Console.WriteLine("Domingo"); break;
            default: Console.WriteLine("Dia invalido"); break;
        }
    }

    // 7
    static void Ejercicio7()
    {
        Console.Write("Primer numero: ");
        double num1 = double.Parse(Console.ReadLine());

        Console.Write("Segundo numero: ");
        double num2 = double.Parse(Console.ReadLine());

        Console.Write("Operacion (+,-,*,/): ");
        char op = char.Parse(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Resultado: " + (num1 + num2));
                break;

            case '-':
                Console.WriteLine("Resultado: " + (num1 - num2));
                break;

            case '*':
                Console.WriteLine("Resultado: " + (num1 * num2));
                break;

            case '/':
                if (num2 != 0)
                    Console.WriteLine("Resultado: " + (num1 / num2));
                else
                    Console.WriteLine("No se puede dividir entre cero.");
                break;

            default:
                Console.WriteLine("Operacion invalida.");
                break;
        }
    }

    // 8
    static void Ejercicio8()
    {
        Console.Write("Ingrese rol (A,E,U,L): ");
        string rol = Console.ReadLine().ToUpper();

        switch (rol)
        {
            case "A":
                Console.WriteLine("Administrador: Control total.");
                break;

            case "E":
                Console.WriteLine("Editor: Puede modificar contenido.");
                break;

            case "U":
                Console.WriteLine("Autor: Puede crear contenido.");
                break;

            case "L":
                Console.WriteLine("Lector: Solo lectura.");
                break;

            default:
                Console.WriteLine("Invitado.");
                break;
        }
    }

    // 9
    static void Ejercicio9()
    {
        Console.WriteLine("1. Cafe");
        Console.WriteLine("2. Te");
        Console.WriteLine("3. Chocolate");
        Console.WriteLine("4. Capuchino");

        Console.Write("Seleccione una opcion: ");
        int bebida = int.Parse(Console.ReadLine());

        switch (bebida)
        {
            case 1:
                Console.WriteLine("Cafe: RD$50");
                break;

            case 2:
                Console.WriteLine("Te: RD$40");
                break;

            case 3:
                Console.WriteLine("Chocolate: RD$60");
                break;

            case 4:
                Console.WriteLine("Capuchino: RD$80");
                break;

            default:
                Console.WriteLine("Opcion no disponible.");
                break;
        }
    }

    // 10
    static void Ejercicio10()
    {
        Console.Write("Ingrese un mes: ");
        string mes = Console.ReadLine().ToLower();

        switch (mes)
        {
            case "diciembre":
            case "enero":
            case "febrero":
                Console.WriteLine("Invierno");
                break;

            case "marzo":
            case "abril":
            case "mayo":
                Console.WriteLine("Primavera");
                break;

            case "junio":
            case "julio":
            case "agosto":
                Console.WriteLine("Verano");
                break;

            case "septiembre":
            case "octubre":
            case "noviembre":
                Console.WriteLine("Otoño");
                break;

            default:
                Console.WriteLine("Mes invalido.");
                break;
        }
    }
}
