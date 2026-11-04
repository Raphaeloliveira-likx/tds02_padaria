using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using backPadaria.Model;

namespace backPadaria.Services
{
    internal class VendaService
    {
        public static void MenuVendas(int funcionarioID)
        {
            bool sair = false;
            while (!sair)
            {
                Console.Clear();
                Console.WriteLine("====== PDV - Padaria Pão & Cia ======");
                Console.WriteLine("1 - Iniciar nova venda");
                Console.WriteLine("0 - Voltar ao menu principal");
                Console.WriteLine("=====================================");
                Console.Write("Digite uma opção: ");

                string? opcao = Console.ReadLine();
                Console.Clear();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            iniciarNovaVenda(funcionarioID);
                            break;
                        case "0":
                            sair = true;
                            break;
                        default:
                            Console.WriteLine("Opção inválida.");
                            Console.ReadKey();   // CORREÇÃO: usuário consegue ler a mensagem
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\nErro na venda: {ex.Message}");
                    Console.WriteLine("\nPressione uma tecla para continuar ...");
                    Console.ReadKey();
                }
            }
        }

        public static void iniciarNovaVenda(int funcionarioID)
        {
            Console.WriteLine("------ Nova Venda ------");

            

            // 2 - Identificação do cliente (opcional)
            Console.WriteLine("ID do cliente (Pressione Enter se não quiser se identificar)");
            int.TryParse(Console.ReadLine(), out int idCliente);

            if (idCliente <= 0) idCliente = 0;
            Cliente? clienteVenda = Cliente.listarPorId(idCliente);

            Console.WriteLine(clienteVenda.Nome);

                        
                // CORREÇÃO: evita NullReferenceException quando não há cliente

                int clienteId = clienteVenda?.Id ?? 0;   // 0 = venda sem cliente identificado

            Compra compraAtiva = new Compra(DateTime.Now, funcionarioID, clienteId);

            // Loop do carrinho
            bool adicionarMais = true;
            while (adicionarMais)
            {
                Console.WriteLine("\n--- Adicionar Produto ---");
                Console.WriteLine("Id do produto ou '0' para finalizar/pagar ");

                int.TryParse(Console.ReadLine(), out int idProduto);

                if (idProduto == 0)
                {
                    adicionarMais = false;
                    continue;
                }

                Produto produto = Produto.listarPorId(idProduto);

                if (produto == null)
                {
                    Console.WriteLine("Produto não encontrado.... Tente novamente");
                    continue;
                }

                Console.Write($"Qual a quantidade de {produto.Nome} | Preço {produto.Preco:c} desejada: ");
                int.TryParse(Console.ReadLine(), out int qtdProduto);

                if (qtdProduto > 0)   // CORREÇÃO: era >= 0
                {
                    compraAtiva.AdicionarItem(produto, qtdProduto);
                    Console.WriteLine($"Total: {compraAtiva.CalcularTotal():c}");
                }
                else
                {
                    Console.WriteLine("Quantidade inválida.");
                }
            }

            // 3 - Checkout
            if (compraAtiva.Itens.Count == 0)
            {
                Console.WriteLine("\nVenda cancelada (Nenhum item foi adicionado).");
                Console.ReadKey();
                return;   // CORREÇÃO: não segue para o pagamento
            }

            // CORREÇÃO: declarado fora do else para ser usado no pagamento
            decimal totalFinal = compraAtiva.CalcularTotal();

            Console.WriteLine("\n ------ RESUMO DA VENDA ------");
            foreach (var item in compraAtiva.Itens)
            {
                Console.WriteLine($"ID: {item.ProdutoId} " +
                    $"| QTD: {item.Quantidade} " +
                    $"| Preço Unit: {item.PrecoCobrado:c} " +
                    $"| Subtotal: {item.CalcularSubtotal():c}");
            }

            Console.WriteLine("-----------------------------------");
            Console.WriteLine($"TOTAL A PAGAR: {totalFinal:c}");
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("\nPressione uma tecla para escolher o pagamento...");
            Console.ReadKey();

            // 4 - Pagamento
            bool sair = false;
            while (!sair)
            {
                Console.Clear();
                Console.WriteLine("===== Formas de Pagamento =====");
                Console.WriteLine($"Total: {totalFinal:c}");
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
                            CartaoCreditoMenu(totalFinal);
                            Environment.Exit(0);   
                            break;

                        case "2":
                            CartaoDebitoMenu(totalFinal);
                            Environment.Exit(0);
                            break;

                        case "3":
                            PixMenu(totalFinal);
                            Environment.Exit(0);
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

        public static void CartaoCreditoMenu(decimal total)
        {
            Console.Clear();
            Console.WriteLine("===== Cartão de Crédito =====");
            Console.WriteLine($"Total: {total:c}");

            int parcelas = LerParcelas(maxParcelas: 12);

           
            decimal valorParcela = Math.Round(total / parcelas, 2);
            decimal ultimaParcela = total - valorParcela * (parcelas - 1);

            Console.Clear();
            Console.WriteLine("===== Pagamento =====");
            Console.WriteLine("Forma escolhida: Cartão de Crédito");
            Console.WriteLine($"Total: {total:c}");

            if (parcelas == 1)
            {
                Console.WriteLine("Pagamento à vista (1x)");
            }
            else if (ultimaParcela == valorParcela)
            {
                Console.WriteLine($"Parcelado em {parcelas}x de {valorParcela:c}");
            }
            else
            {
                Console.WriteLine($"Parcelado em {parcelas}x: {parcelas - 1}x de {valorParcela:c} " +
                                  $"+ última de {ultimaParcela:c}");
            }

            Console.WriteLine("\nVenda finalizada com sucesso!");
            Console.WriteLine("Pressione uma tecla para encerrar...");
            Console.ReadKey();
        }

        private static int LerParcelas(int maxParcelas)
        {
            while (true)
            {
                Console.Write($"\nEm quantas vezes deseja parcelar (1 a {maxParcelas})? ");

                if (int.TryParse(Console.ReadLine(), out int parcelas)
                    && parcelas >= 1 && parcelas <= maxParcelas)
                {
                    return parcelas;
                }

                Console.WriteLine("Quantidade de parcelas inválida. Tente novamente.");
            }
        }

        public static void CartaoDebitoMenu(decimal total)
        {
            Console.Clear();
            Console.WriteLine("===== Pagamento =====");
            Console.WriteLine("Forma escolhida: Cartão de Débito");
            Console.WriteLine($"Total pago: {total:c}");
            Console.WriteLine("\nVenda finalizada com sucesso!");
            Console.WriteLine("Pressione uma tecla para encerrar...");
            Console.ReadKey();
        }

        public static void PixMenu(decimal total)
        {
            Console.Clear();
            Console.WriteLine("===== Pagamento =====");
            Console.WriteLine("Forma escolhida: Pix");
            Console.WriteLine($"Total pago: {total:c}");
            Console.WriteLine("\nVenda finalizada com sucesso!");
            Console.ReadKey();
        }
        private static void FinalizarVenda(Compra compra)
        {

            // 1. Grava a Capa (Compra) e recupera o ID gerado pelo banco
            int idCompraGerado = Compra.Inserir(compra);

            if (idCompraGerado <= 0) throw new Exception("Falha ao registrar a compra");


            // 2. Grava os Detalhes (Itens da Compra)

            foreach (var item in compra.Itens)
            {
                item.CompraId = idCompraGerado;
                ItemCompra.Inserir(item);
            }


        }

    }
}