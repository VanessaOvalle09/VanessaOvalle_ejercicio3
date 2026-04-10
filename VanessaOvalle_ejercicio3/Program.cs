int tipo = int.Parse(Console.ReadLine());
double monto = double.Parse(Console.ReadLine());
int metodo = int.Parse(Console.ReadLine());

string cupon = Console.ReadLine();
string codigo = "";

if (cupon == "S")
{
    codigo = Console.ReadLine();
}

int fraude = int.Parse(Console.ReadLine());

double descuento = 0;
double recargo = 0;

switch (tipo)
{
    case 1:
        if (metodo == 1) descuento = 0.10;
        else if (metodo == 2) descuento = 0.07;
        break;
}

if (cupon == "S")
{
    if (codigo.StartsWith("U") && int.Parse(codigo[codigo.Length - 1].ToString()) % 2 == 0)
    {
        descuento += 0.05;
    }
}

if (fraude == 2 || fraude == 3)
{
    descuento = 0;
    recargo = 0.10;
}

double total = monto - (monto * descuento) + (monto * recargo);

Console.WriteLine("Descuento: " + descuento);
Console.WriteLine("Recargo: " + recargo);
Console.WriteLine("Total: " + total);
