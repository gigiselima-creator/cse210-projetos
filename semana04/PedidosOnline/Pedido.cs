
using System.Collections.Generic;
using System.Linq;

public class Pedido
{
    private List<Produto> _produtos;
    private Cliente _cliente;

    public Pedido(Cliente cliente)
    {
        _cliente = cliente;
        _produtos = new List<Produto>();
    }

    public void AdicionarProduto(Produto produto)
    {
        _produtos.Add(produto);
    }

    public double CalcularFrete()
    {
        if (_cliente.MoraNosEUA())
        {
            return 5.00;
        }

        return 35.00;
    }

    public double CalcularTotal()
    {
        double subtotal = _produtos.Sum(
            produto => produto.CalcularCustoTotal()
        );

        return subtotal + CalcularFrete();
    }

    public string GerarEtiquetaEmbalagem()
    {
        string etiqueta = "ETIQUETA DE EMBALAGEM\n";

        foreach (Produto produto in _produtos)
        {
            etiqueta += $"Produto: {produto.GetNome()}";
            etiqueta += $" | ID: {produto.GetId()}\n";
        }

        return etiqueta;
    }

    public string GerarEtiquetaEnvio()
    {
        return "ETIQUETA DE ENVIO\n" +
               $"Cliente: {_cliente.GetNome()}\n" +
               _cliente.GetEndereco().ObterEnderecoCompleto();
    }
}
