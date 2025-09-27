namespace Aula_5_Console_app
{
    public class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Selecione uma opção: ");
                Console.WriteLine("1 - Veículos");
                Console.WriteLine("2 - Conta bancária");
                Console.WriteLine("0 - Sair");
                Console.WriteLine();
                Console.WriteLine("Opção: ");
                string opcao = Console.ReadLine();
                Console.Clear();

                switch (opcao)
                {
                    case "1":

                        while (true)
                        {
                            Console.WriteLine("Selecione uma opção: ");
                            Console.WriteLine("1 - Veiculo");
                            Console.WriteLine("2 - Carro");
                            Console.WriteLine("3 - Moto");
                            Console.WriteLine("0 - Voltar ao menu principal");
                            Console.WriteLine();
                            Console.WriteLine("Opção: ");
                            string veic = Console.ReadLine();
                            Console.WriteLine();

                            if (veic == "1")
                            {
                                Veiculo veiculo = new Veiculo();
                                veiculo.Ligar();
                                Console.WriteLine("Tecle ENTER para continuar");
                                Console.ReadLine();
                                Console.Clear();
                            }
                            else if (veic == "2")
                            {
                                Carro carro = new Carro();
                                carro.AbrirPortaMala();
                                Console.WriteLine("Tecle ENTER para continuar");
                                Console.ReadLine();
                                Console.Clear();
                            }
                            else if (veic == "3")
                            {
                                Moto moto = new Moto();
                                moto.Empinar();
                                Console.WriteLine("Tecle ENTER para continuar");
                                Console.ReadLine();
                                Console.Clear();
                            }
                            else if (veic == "0")
                            {
                                Console.Clear();
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Opção inválida");
                                Console.WriteLine("Tecle ENTER para continuar");
                                Console.ReadLine();
                            }
                        }
                        break;

                    case "2":
                        ContaCorrente conta = new ContaCorrente();
                        conta.ExibirMenu();
                        break;

                    case "0":
                        return;

                    default:
                        break;
                }
            }
        }
    }
}
