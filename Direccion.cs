using System;

namespace MiEmpresa1;

public class Direccion
{
    public string CalleNumero { get; set; }  //Juarez # 10
    public string Colonia { get; set; }  //Centro
    public string CP { get; set; } //40000
    public string Ciudad { get; set; } //Iguala de la Independencia
    public string Estado { get; set; }  //Guerrero
    public string Pais { get; set; }  //Mexico

    public Direccion()
    {

    }

    public Direccion(string callenum, string colonia, string cp, string ciudad, string estado, string pais)
    {
        this.CalleNumero = callenum;
        this.Colonia = colonia;
        this.CP = cp;
        this.Ciudad = ciudad;
        this.Estado = estado;
        this.Pais = pais;
    }

    public override string ToString()
    {
        return $"{this.CalleNumero} - {this.Colonia} ({this.Ciudad}, {this.Estado} - {this.Pais})\nCP {this.CP}";
    }


}
