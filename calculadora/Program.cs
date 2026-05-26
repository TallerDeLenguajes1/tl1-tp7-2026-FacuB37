using SpaceCalculator;
double LeerNumero()
{
    bool valido=false;
    double num=0;
    string s=Console.ReadLine();
    do{
        if(double.TryParse(s, out num))
        {
            valido=true;
        }
        else
        {
            Console.WriteLine("ingrese un numero valido");
            s=Console.ReadLine();
        }
    }while(valido==false);
    return num;
}


Calculadora calculadora1=new Calculadora();
Console.WriteLine("ingrese numero inicial:");
calculadora1.Set(LeerNumero());
char op;
do
{
    Console.WriteLine("ingrese operacion ,L para trabajar con un nuvo numero o ! para salir ");
    op=Console.ReadLine()[0];
    switch (op)
    {
        case '+':
            Console.WriteLine("sumar:");
            calculadora1.Sumar(LeerNumero());
            Console.WriteLine("resultado:"+calculadora1.Get());
        break;
        case '-':
            Console.WriteLine("restar:");
            calculadora1.Restar(LeerNumero());
            Console.WriteLine("resultado:"+calculadora1.Get());
        break;
        case '*':
            Console.WriteLine("prodcuto:");
            calculadora1.Multiplicar(LeerNumero());
            Console.WriteLine("resultado:"+calculadora1.Get());
        break;
        case '/':
            Console.WriteLine("division:");
            calculadora1.Dividir(LeerNumero());
            Console.WriteLine("resultado:"+calculadora1.Get());
        break;
        case 'L':
            Console.WriteLine("nuevo numero:");
            calculadora1.Limpiar();
            calculadora1.Set(LeerNumero());
        break;
        case '!':
            calculadora1.Limpiar();
        break;
        default:
            Console.WriteLine("operacion no valida");
        break;
    }
}while(op!='!');
