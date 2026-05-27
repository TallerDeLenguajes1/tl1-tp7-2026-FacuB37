namespace SpaceEmpleados
{
    enum Cargos
    {
        Auxiliar,
        Administrativo,
        Ingeniero,
        Especialista,
        Investigador
    }

    class Empleado
    {
        string nombre;
        string apellido;
        DateTime fechaDeNacimiento;
        char estadoCivil;
        DateTime fechaDeIngreso;
        double sueldoBasico;
        Cargos cargo;

        public void SetNombre(string nombre)
        {
            this.nombre=nombre;
        }
        public void SetApellido(string apellido)
        {
            this.apellido=apellido;
        }
        public void SetNacimiento(DateTime fechaDeNacimiento)
        {
            this.fechaDeNacimiento=fechaDeNacimiento;
        }
        public void SetEstado(char estadoCivil)
        {
            this.estadoCivil=estadoCivil;
        }
        public void SetIngreso(DateTime fechaDeIngreso)
        {
            this.fechaDeIngreso=fechaDeIngreso;
        }
        public void SetSueldo(double sueldoBasico)
        {
            this.sueldoBasico=sueldoBasico;
        }
        public void SetCargo(Cargos cargo)
        {
            this.cargo=cargo;
        }

        public string GetNombre()
        {
            return nombre;
        }
        public string GetApellido()
        {
            return apellido;
        }
        public DateTime GetNacimiento()
        {
            return fechaDeNacimiento;
        }
        public char GetEstado()
        {
            return estadoCivil;
        }
        public DateTime GetIngreso()
        {
            return fechaDeIngreso;
        }
        public double GetSueldo()
        {
            return sueldoBasico;
        }
        public Cargos GetCargo()
        {
            return cargo;
        }
        public int Antiguedad()
        {
            int antiguedad=DateTime.Today.Year-fechaDeIngreso.Year;
            return antiguedad;
        }

        public int Edad()
        {
            int edad=DateTime.Today.Year-fechaDeNacimiento.Year;
            return edad;
        }

        public int Jubilacion()
        {
            int años=Edad();
            int añosFaltantes=65-años;
            if (añosFaltantes <= 0)
            {
                return 0;
            }
            return añosFaltantes;
        }

        public double Salario()
        {
            double adicional=0;
            if (Antiguedad() >= 0 && Antiguedad() <20)
            {
                adicional=sueldoBasico*0.01*Antiguedad();
            }
            else
            {
                adicional=sueldoBasico*0.25;
            }

            if(cargo==Cargos.Ingeniero || cargo == Cargos.Especialista)
            {
                adicional*=1.50;
            }
            if (estadoCivil == 'C')
            {
                adicional+=150000;
            }
            return sueldoBasico + adicional;
        }


    }
}