// See https://aka.ms/new-console-template for more information
using MiEmpresa1;
// Direccion direcionEmpleado = new Direccion();
// Empleado empleadoContratar = new Empleado();
// List<Empleado> empleados = new List<Empleado>();

// List<Direccion> direcciones = new List<Direccion>();







List<Empleado> empleados = new List<Empleado>();
List<Direccion> direcciones = new List<Direccion>();


Console.WriteLine("\t\tLos Gallos de tijuana");
Console.WriteLine("*************************************************************");
Console.Write("Desea iniciar?(s/n)");
char reespuestaIniciar = char.Parse(Console.ReadLine());

while (reespuestaIniciar == 's')
{
    Console.WriteLine("**************************************************************");
    Console.WriteLine("Elija una  opcionón:");
    Console.WriteLine("1)Añadir empleado\n2)Informacion personal\n3)Salir");
    char respuestaMenu = char.Parse(Console.ReadLine());

    switch (respuestaMenu)
    {
        case '1':
            Console.Write("Nombre de la persona:");
            Empleado empleadosContratar = new Empleado();
            string nombreEmpleado = Console.ReadLine();
            empleadosContratar.Nombre = nombreEmpleado;
            Console.Write("Email de la persona:");
            string emailEmpleado = Console.ReadLine();
            empleadosContratar.Email = emailEmpleado;

            Console.Write("Contacto:");
            string contactoEmpleado = Console.ReadLine();
            Console.Write("Ingresa que tipo de telefono es\n1.Celular\n2.Casa\n3.Trabajo");
            byte tipoTelefono = byte.Parse(Console.ReadLine());
            empleadosContratar.Telefonos.Add(new Telefono(contactoEmpleado, (TipoTelefonoEnum)tipoTelefono));

            // Console.Write("Deseas añadir más contactos?(s/n):");
            // string masContactos=Console.ReadLine();
            string cicloContactos = "s";
            while (cicloContactos == "s")
            {
                Console.WriteLine("Ingrese el sigueiente contacto");
                string nuevoContacto = Console.ReadLine();
                Console.WriteLine("Ingresa que tipo de telefono es\n1.Celular\n2.Casa\n3.Trabajo");
                byte otroTipoTelefono = byte.Parse(Console.ReadLine());
                empleadosContratar.Telefonos.Add(new Telefono(nuevoContacto, (TipoTelefonoEnum)otroTipoTelefono));
                Console.Write("Deseas añadir más contactos?(s/n)");
                cicloContactos = Console.ReadLine().ToLower();

            }

            Console.Write("Fecha de nacimiento:");
            string nacimientoEmpleado = Console.ReadLine();
            empleadosContratar.FechaNacimiento = DateOnly.Parse(nacimientoEmpleado);
            Console.Write("Pais donde recide:");
            string paisEmpleado = Console.ReadLine();
            empleadosContratar.Direccion.Pais = paisEmpleado;
            Console.Write("Estado/Provincia:");
            string estadoEmpleado = Console.ReadLine();
            empleadosContratar.Direccion.Estado = estadoEmpleado;
            Console.Write("Ciudad:");
            string ciudadEmpleado = Console.ReadLine();
            empleadosContratar.Direccion.Ciudad = ciudadEmpleado;
            Console.Write("Colonia:");
            string coloniaEmpleado = Console.ReadLine();
            empleadosContratar.Direccion.Colonia = coloniaEmpleado;
            Console.Write("Calle:");
            string calleEmpleado = Console.ReadLine();
            empleadosContratar.Direccion.CalleNumero = calleEmpleado;
            Console.Write("Codigo postal:");
            string cpEmpleado = Console.ReadLine();
            empleadosContratar.Direccion.CP = cpEmpleado;
            Console.Write("Desea contratar a esta persona?(s/n):");
            char respuestaContratar = char.Parse(Console.ReadLine());


            if (respuestaContratar == 's')
            {

                Console.Write("Id del empleado:");
                int idEmpleado = int.Parse(Console.ReadLine());
                Console.Write("Tarifa por hora del empleado:");
                decimal trarifaEmpleado = decimal.Parse(Console.ReadLine());
                empleadosContratar.Contratar(DateTime.Now, trarifaEmpleado);
                Console.Write("Salario del empleado (horas completas a la semana):");
                decimal salarioEmpleado = decimal.Parse(Console.ReadLine());

                Console.Write("Es casado?(s/n)");
                string casadoEmpleado = Console.ReadLine().ToLower();
                bool esCasado;
                if (casadoEmpleado == "s")
                {
                    esCasado = true;
                }
                else
                {
                    esCasado = false;
                }//del if casado

                Direccion direccionesEmpleados = new Direccion();
                //Direccion direccionesEmpleados = new Direccion(calleEmpleado, coloniaEmpleado, cpEmpleado, ciudadEmpleado, estadoEmpleado, paisEmpleado);
                //Empleado empleadosContratar = new Empleado(idEmpleado, nombreEmpleado, emailEmpleado, fechaNacimientoEmpleado, DateTime.Now, 0, trarifaEmpleado, salarioEmpleado, esCasado, direccionesEmpleados);
                //numeroEmpleado++;
                direcciones.Add(direccionesEmpleados);
                empleados.Add(empleadosContratar);


            }
            else
            {
                Console.WriteLine("PERSONA NO CONTRATADA");

            }
            Console.WriteLine("*****************************************************************");



            break;

        case '2':
            Console.WriteLine("\t\tLista de empleados");
            Console.WriteLine("******************************************************");
            //int numeroEmpleado = 1;
            string verDeNuevo = "s";
            while (verDeNuevo == "s")
            {
                int numeroEmpleado = 1;
                foreach (Empleado empleado in empleados)
                {
                    // Console.Write("Horas trabajadas del empleado:");
                    // byte horasEmpleado = byte.Parse(Console.ReadLine());
                    // Console.WriteLine(empleado);
                    // empleado.RealizarTrabajo(horasEmpleado);
                    // empleado.RealizarPago();
                    // Console.WriteLine("***************************************");

                    Console.WriteLine($"{numeroEmpleado}.- {empleado.Nombre}");
                    numeroEmpleado++;
                    Console.WriteLine("**************************************************");

                }//foreach mostrar lista de empleados
                Console.Write("Selecciona el numero del empleado para ver su información (presione 0 para salir):");
                int verInfoEmpleado = int.Parse(Console.ReadLine());
                if (verInfoEmpleado == 0)
                {
                    break;
                }
                else
                {

                    Console.WriteLine(empleados[verInfoEmpleado - 1]);

                }
                Console.WriteLine("Desea ver la informacion de otro empleado?:(s/n):");
                verDeNuevo = Console.ReadLine();
                if (verDeNuevo == "n")
                {
                    break;
                }
            }//while de ver empleados






            break;
        case '3':
            Console.WriteLine("Saliendo del programa");
            break;

    }






}















