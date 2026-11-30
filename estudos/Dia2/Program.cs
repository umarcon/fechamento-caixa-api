Console.WriteLine("Consultando saldo...");
var saldo = await SimularConsultaAsync();
Console.WriteLine($"Saldo: {saldo:C}");

async Task<decimal> SimularConsultaAsync()
{
    await Task.Delay(2000);   // "o banco levou 2 segundos"
    return 200m;
}


var caixa = new Caixa(numero: 1, operador: "Ulisses", fundoTroco: 200m);

caixa.Lancar(new MovimentoCaixa(1, TipoMovimento.Venda, 50m, FormaPagamento.Dinheiro, DateTime.Now));
caixa.Lancar(new MovimentoCaixa(2, TipoMovimento.Venda, 120m, FormaPagamento.Pix, DateTime.Now));
caixa.Lancar(new MovimentoCaixa(3, TipoMovimento.Venda, 80m, FormaPagamento.Credito, DateTime.Now));
caixa.Lancar(new MovimentoCaixa(4, TipoMovimento.Suprimento, 100m, FormaPagamento.Dinheiro, DateTime.Now, "Reforço de troco"));
caixa.Lancar(new MovimentoCaixa(5, TipoMovimento.Sangria, 150m, FormaPagamento.Dinheiro, DateTime.Now, "Envio ao cofre"));

Console.WriteLine($"Saldo esperado em dinheiro: {caixa.SaldoEmDinheiro():C}");
Console.WriteLine("--- Vendas por forma de pagamento ---");

var totaisPorForma = caixa.Movimentos
    .Where(m => m.Tipo == TipoMovimento.Venda)
    .GroupBy(m => m.Forma)
    .Select(g => new {Forma = g.Key, Total = g.Sum(m => m.Valor)})
    .OrderBy(t => t.Forma);

var maiorSangria = caixa.Movimentos
    .Where(m => m.Tipo is TipoMovimento.Sangria)
    .Max(m => m.Valor);

var vendaPix = caixa.Movimentos
    .Any(m => m.Tipo == TipoMovimento.Venda 
        && m.Forma == FormaPagamento.Pix 
        && m.Valor >= 100);

var ultimasVendas = caixa.Movimentos
    .OrderByDescending(m => m.DataHora)
    .Take(3);

foreach (var t in totaisPorForma)
    Console.WriteLine($"{t.Forma}=: {t.Total:C}");

enum FormaPagamento {Dinheiro, Debito, Credito, Pix}
enum TipoMovimento {Venda, Suprimento, Sangria, Estorno}

record MovimentoCaixa(
    int Id,
    TipoMovimento Tipo,
    decimal Valor,
    FormaPagamento Forma,
    DateTime DataHora,
    string? Motivo = null);

class Caixa
{
    public int Numero { get; }
    public string Operador { get; }
    public decimal FundoTroco { get; }
    public List<MovimentoCaixa> Movimentos { get; } = new();

    public Caixa(int numero, string operador, decimal fundoTroco)
    {
        if (string.IsNullOrWhiteSpace(operador))
            throw new ArgumentException("Operador é obrigatório.");

        if (fundoTroco < 0)
            throw new ArgumentException("Fundo de troco não pode ser negativo.");
            
        Numero = numero;
        Operador = operador;
        FundoTroco = fundoTroco;
    }

    public void Lancar(MovimentoCaixa movimento) => Movimentos.Add(movimento);

    // RN15: dinheiro esperado = fundo + vendas + suprimentos - sangrias - estornos
    public decimal SaldoEmDinheiro()
    {
        var emDinheiro = Movimentos.Where(m => m.Forma == FormaPagamento.Dinheiro);
        var entradas = emDinheiro
            .Where(m => m.Tipo is TipoMovimento.Venda or TipoMovimento.Suprimento)
            .Sum(m => m.Valor);
        var saidas = emDinheiro
            .Where(m => m.Tipo is TipoMovimento.Sangria or TipoMovimento.Estorno)
            .Sum(m => m.Valor);
        return FundoTroco + entradas - saidas;
    }
}