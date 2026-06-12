char opcion;

do 
{
    Console.WriteLine("Ingrese una opción entre A, B y C");
    
    opcion = char.Parse(Console.ReadLine()! );

    switch(opcion)
    {
        case 'A': Console.WriteLine("Ha elegido la opcion A.");
            break;
        case 'B': Console.WriteLine("Ha elegido la opcion B.");
            break;
        case 'C': Console.WriteLine("Ha elegido la opcion C.");
            break;
        default: Console.WriteLine("Opción incorrecta. Vuelva a intentar: ");
            break;
    }
}


while(opcion != 'A' && opcion != 'B' && opcion != 'C');