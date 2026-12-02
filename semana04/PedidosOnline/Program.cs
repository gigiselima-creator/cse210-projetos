
using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=================================");
        Console.WriteLine("       SISTEMA DE PEDIDOS ONLINE");
        Console.WriteLine("=================================");

        // PRIMEIRO PEDIDO
        Endereco endereco1 = new Endereco(
            "123 Main Street",
            "Orlando",
            "Florida",
            "USA"
        );

        Cliente cliente1 = new Cliente(
            "John Smith",
            endereco1
        );

        Pedido pedido1 = new Pedido(cliente1);

        pedido1.AdicionarProduto(
            new Produto("Notebook", "P001", 800.00, 1)
        );

        pedido1.AdicionarProduto(
            new Produto("Mouse", "P002", 25.00, 2)
        );

        pedido1.AdicionarProduto(
            new Produto("Teclado", "P003", 50.00, 1)
        );

        // SEGUNDO PEDIDO
        Endereco endereco2 = new Endereco(
            "Rua das Flores, 150",
            "Maracanaú",
            "Ceará",
            "Brasil"
        );

        Cliente cliente2 = new Cliente(
            "Maria Oliveira",
            endereco2
        );

        Pedido pedido2 = new Pedido(cliente2);

        pedido2.AdicionarProduto(
            new Produto("Celular", "P004", 1200.00, 1)
        );

        pedido2.AdicionarProduto(
            new Produto("Fone de ouvido", "P005", 80.00, 2)
        );

        pedido2.AdicionarProduto(
            new Produto("Carregador", "P006", 40.00, 1)
        );

        // EXIBIÇÃO DOS PEDIDOS
        Console.WriteLine("\n\n========== PEDIDO 1 ==========");

        Console.WriteLine(pedido1.GerarEtiquetaEmbalagem());

        Console.WriteLine(pedido1.GerarEtiquetaEnvio());

        Console.WriteLine(
            $"\nFrete: ${pedido1.CalcularFrete():F2}"
        );

        Console.WriteLine(
            $"TOTAL DO PEDIDO: ${pedido1.CalcularTotal():F2}"
        );

        Console.WriteLine("\n\n========== PEDIDO 2 ==========");

        Console.WriteLine(pedido2.GerarEtiquetaEmbalagem());

        Console.WriteLine(pedido2.GerarEtiquetaEnvio());

        Console.WriteLine(
            $"\nFrete: ${pedido2.CalcularFrete():F2}"
        );

        Console.WriteLine(
            $"TOTAL DO PEDIDO: ${pedido2.CalcularTotal():F2}"
        );

        Console.WriteLine("\n=================================");
        Console.WriteLine("       PEDIDOS FINALIZADOS");
        Console.WriteLine("=================================");
    }
}
