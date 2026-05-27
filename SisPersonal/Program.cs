using SpaceEmpleados;

Empleado[] empleados = new Empleado[3];

empleados[0]=new Empleado();
empleados[0].SetNombre("Armando");
empleados[0].SetApellido("Paredes");
empleados[0].SetNacimiento(new DateTime(2000,12,10)); 
empleados[0].SetEstado('C');
empleados[0].SetIngreso(new DateTime(2021,3,20));
empleados[0].SetSueldo(355000);
empleados[0].SetCargo(Cargos.Especialista); 


empleados[1]=new Empleado();
empleados[1].SetNombre("Alan");
empleados[1].SetApellido("Brito");
empleados[1].SetNacimiento(new DateTime(1980,10,15)); 
empleados[1].SetEstado('S');
empleados[1].SetIngreso(new DateTime(2003,4,7));
empleados[1].SetSueldo(420000);
empleados[1].SetCargo(Cargos.Ingeniero); 

empleados[2]=new Empleado();
empleados[2].SetNombre("Sancho");
empleados[2].SetApellido("Panza");
empleados[2].SetNacimiento(new DateTime(1968,12,10)); 
empleados[2].SetEstado('C');
empleados[2].SetIngreso(new DateTime(1990,7,28));
empleados[2].SetSueldo(500000);
empleados[2].SetCargo(Cargos.Administrativo); 

double montoSueldos=0;
for (int i = 0; i < 0; i++)
{
    montoSueldos+=empleados[i].Salario();
}
int proxJubilarse=0;
for (int i = 0; i < 3; i++)
{
    if (empleados[i].Jubilacion() < empleados[proxJubilarse].Jubilacion())
    {
        proxJubilarse=i;
    }
}

Console.WriteLine("Empleado:"+(proxJubilarse+1));
Console.WriteLine("Nombre: " + empleados[proxJubilarse].GetNombre());
Console.WriteLine("Apellido: " + empleados[proxJubilarse].GetApellido());
Console.WriteLine("Nacimiento: " + empleados[proxJubilarse].GetNacimiento());
Console.WriteLine("Estado Civil: " + empleados[proxJubilarse].GetEstado());
Console.WriteLine("Ingreso: " + empleados[proxJubilarse].GetIngreso());
Console.WriteLine("Sueldo Basico: " + empleados[proxJubilarse].GetSueldo());
Console.WriteLine("Cargo: " + empleados[proxJubilarse].GetCargo());
Console.WriteLine("Edad: " + empleados[proxJubilarse].Edad());
Console.WriteLine("Años para jubilarse: " + empleados[proxJubilarse].Jubilacion());
Console.WriteLine("Antiguedad en la empresa: " + empleados[proxJubilarse].Antiguedad());
Console.WriteLine("Salario: " + empleados[proxJubilarse].Salario());