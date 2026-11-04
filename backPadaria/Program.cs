using backPadaria.Model;
using backPadaria.Service;
using backPadaria.Services;
using MySqlConnector;
using System.ComponentModel.Design;
using System.Reflection.Metadata.Ecma335;

namespace backPadaria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var resultado = LoginService.FazerLoginMenu();

            if (resultado.Funcionario != null)
            {
                int idFuncionario = resultado.Funcionario.Id;
                string perfilFuncionario = resultado.Perfil;

                Console.WriteLine($"=== MENU PRINCIPAL | operador: {resultado.Funcionario.Nome}===");

                VendaService.MenuVendas(idFuncionario);
            }
        }
    }
}