using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace backPadaria
{

    internal class FormaPagamento
    {
        public static void MenuPagamento()
        {
            bool sair = false;

            while (!sair)
            {
                Console.Clear();

                Console.WriteLine("===== Formas de Pagamento =====");
                Console.WriteLine("1 - Cartão de crédito");
                Console.WriteLine("2 - Cartão de débito");
                Console.WriteLine("3 - Pix");
                Console.WriteLine("0 - Voltar");
                Console.WriteLine("===============================");
                Console.Write("Digite uma opção: ");

                string? opcao = Console.ReadLine();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            CartaoCreditoMenu();
                            sair = true;
                            break;

                        case "2":
                            CartaoDebitoMenu();
                            sair = true;
                            break;

                        case "3":
                            PixMenu();
                            sair = true;
                            break;

                        case "0":
                            sair = true;
                            break;

                        default:
                            Console.WriteLine("Opção inválida.");
                            Console.ReadKey();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERRO DE VALIDAÇÃO]: {ex.Message}");
                    Console.ReadKey();
                }
            }
        }

        public static void CartaoCreditoMenu()
        {
            Console.WriteLine("Cartão de Crédito");
            Console.ReadKey();
        }

        public static void CartaoDebitoMenu()
        {
            Console.WriteLine("Cartão de Débito");
            Console.ReadKey();
        }

        public static void PixMenu()
        {
            Console.WriteLine("Pix");
            Console.ReadKey();
        }
    }
}
