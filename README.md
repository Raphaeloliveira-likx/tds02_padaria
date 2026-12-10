# tds02_padaria

Aplicação em C# (.NET 9) para uma padaria, desenvolvida nas aulas da **UC07 — Programação com aplicação desktop com integração a banco de dados**, do curso Técnico em Desenvolvimento de Sistemas (Senac Itaquera).

## O que o projeto faz

Sistema para a gestão de uma padaria, com login de funcionário e registro de vendas no banco de dados. O projeto está organizado em camadas:

- `Model` — Cliente, Compra, Fornecedor, Funcionario, ItemCompra, LoginFuncionario, Marca, MarcaFornecedor, Produto e ProdutoFabricado
- `Services` — Cliente, Funcionario, Login, Marca, Produto, ProdutoFabricado e Venda
- `Banco` — classe que centraliza a conexão com o banco de dados `padaria_bd`

## Tecnologias utilizadas

- **C#** — .NET 9
- **MySQL / MariaDB** — banco de dados `padaria_bd`
- **MySqlConnector** — acesso ao banco de dados

## Principais funcionalidades

- Login de funcionário
- Cadastro e consulta de clientes, funcionários, fornecedores, marcas e produtos (incluindo produtos fabricados)
- Registro de vendas (compras) com itens e forma de pagamento, gravadas no banco de dados
- Menu de vendas, acessado após o login

## Como executar

1. Instale o .NET 9 SDK e um servidor MySQL/MariaDB.
2. Crie o banco de dados `padaria_bd` e as tabelas do projeto.
3. Defina a variável de ambiente DB_CONNECTION_STRING com a conexão do MySQL/MariaDB antes de executar o projeto.
4. Abra `tds02_padaria.sln` no Visual Studio ou execute:

   ```bash
   dotnet run --project backPadaria
   ```

5. Faça login com um funcionário cadastrado e use o menu de vendas.
