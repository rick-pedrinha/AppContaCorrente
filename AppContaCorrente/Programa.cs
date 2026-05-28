using AppContaCorrente.Model;



ContaCorrente contaCorrente = new ContaCorrente();

Console.WriteLine("Digite o número da conta corrente: ");
contaCorrente.NumeroConta = Console.ReadLine();


Console.WriteLine("Digite o nome do cliente: ");
contaCorrente.Nome= Console.ReadLine();

Console.WriteLine("Digite o número da conta corrente: ");

Console.WriteLine($"O saldo do Cliente {contaCorrente.Nome}" + 
                  $"é de R$ {contaCorrente.Saldo}");