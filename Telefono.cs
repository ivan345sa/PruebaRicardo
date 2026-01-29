using System;

namespace MiEmpresa1;

public class Telefono
{
    public string Numero { get; set; }
    public TipoTelefonoEnum Tipo { get; set; }


    public Telefono() { }

    public Telefono(string numero, TipoTelefonoEnum tipo)
    {
        this.Numero = numero;
        this.Tipo = tipo;
    }


    public override string ToString()
    {
        return $"{this.Numero} - {this.Tipo}";
    }


}
