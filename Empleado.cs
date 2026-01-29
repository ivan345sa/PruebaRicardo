using System;

namespace MiEmpresa1;

public class Empleado
{

    public int Id { get; set; }
    public string Nombre { get; set; }
    public string Email { get; set; }
    public List<Telefono> Telefonos { get; set; } = [];
    public DateOnly FechaNacimiento { get; set; }
    public DateTime FechaIngreso { get; set; }
    public byte NumeroHorasTrabajadas { get; set; }
    public decimal TarifaporHora { get; set; }
    public decimal Salario { get; set; }
    public bool Casado { get; set; }
    // public List<TipoTelefonoenum> Telefonos { get; set; } = []; //[] crea una lista vacia
    public Direccion Direccion { get; set; } = new();

    // {
    public byte Edad => (byte)(DateTime.Today.Year - FechaNacimiento.Year);
    //     get
    //     {
    //         return (byte)(DateTime.Today.Year - this.FechaNacimiento.Year);
    //     }
    // }

    public Empleado()
    { }//0

    public Empleado(int id, string nombre, string email, DateOnly fechaNacimiento, DateTime fechaIngreso, byte numeroHorasTrabajadas, decimal tarifaporHora, decimal salario, bool casado, Direccion direccion)
    {
        this.Id = id;
        this.Nombre = nombre;
        this.Email = email;

        this.FechaNacimiento = fechaNacimiento;
        this.FechaIngreso = fechaIngreso;
        this.NumeroHorasTrabajadas = numeroHorasTrabajadas;
        this.TarifaporHora = tarifaporHora;
        this.Salario = salario;
        this.Casado = casado;
        this.Direccion = direccion;

    }//1

    public Empleado(int id, string nombre, string email, decimal salario, Direccion direccion)
    {
        this.Id = id;
        this.Nombre = nombre;
        this.Email = email;
        this.Salario = salario;
        this.Direccion = direccion;
    }


    public void Contratar(DateTime fechaalta, decimal tarifa)
    {
        this.FechaIngreso = fechaalta;
        this.TarifaporHora = tarifa;
    }


    public void RealizarTrabajo()
    {
        //this.NumeroHorasTrabajadas++;
        RealizarTrabajo(1);
    }

    public void RealizarTrabajo(byte horas)
    {
        byte total = (byte)(this.NumeroHorasTrabajadas + horas);
        if (total <= 8)
        {
            this.NumeroHorasTrabajadas += horas;
            Console.WriteLine($"{this.Nombre} tiene {this.NumeroHorasTrabajadas} horas trabajadas");
        }
        else
        {
            Console.WriteLine("nacido para la chamba, pero lo no dejan trabajar");
        }

    }

    public decimal RealizarPago()
    {
        this.Salario = (decimal)(this.TarifaporHora * this.NumeroHorasTrabajadas);
        Console.WriteLine($"Tu pago es de {this.Salario}");
        byte horasdia = this.NumeroHorasTrabajadas;
        Console.WriteLine($"Trabajaste {horasdia} horas ");
        this.NumeroHorasTrabajadas = 0;
        return Salario;
    }

    public string MostrarTelefonos()
    {
        string resul = "";
        Console.WriteLine($"{this.Nombre} tiene {this.Telefonos.Count} registrados");
        for (int i = 0; i < this.Telefonos.Count; i++)
        {
            resul += $"\n{i + 1}.-{this.Telefonos[i]}";
        }
        return resul;
    }

    public override string ToString()
    {
        return $"Id:{this.Id}-{this.Nombre} ({this.Edad} años)\nFecha de nacimiento:{this.FechaNacimiento}\n{this.Email}\n{MostrarTelefonos()} \nIngreso:{this.FechaIngreso}\nHoras trabajadas:{this.NumeroHorasTrabajadas}\n Casado?{this.Casado}\nDireccion:{this.Direccion}";
    }


}//de la clase

