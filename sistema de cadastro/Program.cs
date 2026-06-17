using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace sistema_de_cadastro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;
            while (opcao != 10)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(@"
░██████╗██╗░██████╗████████╗███████╗███╗░░░███╗░█████╗░  ██████╗░███████╗
██╔════╝██║██╔════╝╚══██╔══╝██╔════╝████╗░████║██╔══██╗  ██╔══██╗██╔════╝
╚█████╗░██║╚█████╗░░░░██║░░░█████╗░░██╔████╔██║███████║  ██║░░██║█████╗░░
░╚═══██╗██║░╚═══██╗░░░██║░░░██╔══╝░░██║╚██╔╝██║██╔══██║  ██║░░██║██╔══╝░░
██████╔╝██║██████╔╝░░░██║░░░███████╗██║░╚═╝░██║██║░░██║  ██████╔╝███████╗
╚═════╝░╚═╝╚═════╝░░░░╚═╝░░░╚══════╝╚═╝░░░░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚══════╝

░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░");
                Console.ResetColor();
                Console.WriteLine("\n 1- cadastro de animes");
                Console.WriteLine("\n 2- cadastro de supers");
                Console.WriteLine("\n 3- cadastro de séries");
                Console.WriteLine("\n 4- cadastro de locadora de vhs");
                Console.WriteLine("\n 5- cadastro de oficina de mecânica");
                Console.WriteLine("\n 6- cadastro de livros");
                Console.WriteLine("\n 7- cadastro de restaurante");
                Console.WriteLine("\n 8- cadastro de jogos");
                Console.WriteLine("\n 9- cadastro de músicas");
                Console.WriteLine("\n 10- sair");
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n digite a opção escolhida: ");
                Console.ResetColor();
                opcao = int.Parse(Console.ReadLine());
                switch (opcao)
                {
                    case 1:
                        cadastrodeanimes();
                        break;
                    case 2:
                        cadastrosupers();
                        break;
                    case 3:
                        cadastrodeséries();
                        break;
                    case 4:
                        cadastrodelocadoradevhs();
                        break;
                    case 5:
                        cadastrodeoficinademecânica();
                        break;
                    case 6:
                        cadastrodelivros();
                        break;
                    case 7:
                        cadastroderestaurante();
                        break;
                    case 8:
                        cadastrodejogos();
                        break;
                    case 9:
                        cadastroMusicas();
                        break;
                    case 10:
                        sair();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("opção inválida!!!");
                        Console.ResetColor();
                        Thread.Sleep(2000);
                        break;

                }
            }
        }
        static void cadastrodeanimes()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░█████╗░███╗░░██╗██╗███╗░░░███╗███████╗░██████╗
██╔══██╗████╗░██║██║████╗░████║██╔════╝██╔════╝
███████║██╔██╗██║██║██╔████╔██║█████╗░░╚█████╗░
██╔══██║██║╚████║██║██║╚██╔╝██║██╔══╝░░░╚═══██╗
██║░░██║██║░╚███║██║██║░╚═╝░██║███████╗██████╔╝
╚═╝░░╚═╝╚═╝░░╚══╝╚═╝╚═╝░░░░░╚═╝╚══════╝╚═════╝░");
            Console.WriteLine("\n nome do anime: ");
            string nomeanime = Console.ReadLine();
            Console.WriteLine("\n quantidade de eps: ");
            int quantidadeeps = int.Parse(Console.ReadLine());
            Console.WriteLine("\n digite o ano do anime: ");
            int anodoanime = int.Parse(Console.ReadLine());
            Console.WriteLine("\n personagem principal do anime: ");
            string personagemprincipal = Console.ReadLine();
            Console.WriteLine("\n categoria do anime: ");
            string categoriaanime = Console.ReadLine();
            Console.WriteLine("\n classificação do anime: ");
            int classificaçãoanime = int.Parse(Console.ReadLine());
            Console.WriteLine("\n  avaliação do anime: ");
            double avaliaçãoanime = double.Parse(Console.ReadLine());
            Console.WriteLine("cadastrado com sucesso!");
            Thread.Sleep(2000);
            Console.Clear();
        }
        static void cadastrosupers()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░██████╗██╗░░░██╗██████╗░███████╗██████╗░░██████╗
██╔════╝██║░░░██║██╔══██╗██╔════╝██╔══██╗██╔════╝
╚█████╗░██║░░░██║██████╔╝█████╗░░██████╔╝╚█████╗░
░╚═══██╗██║░░░██║██╔═══╝░██╔══╝░░██╔══██╗░╚═══██╗
██████╔╝╚██████╔╝██║░░░░░███████╗██║░░██║██████╔╝
╚═════╝░░╚═════╝░╚═╝░░░░░╚══════╝╚═╝░░╚═╝╚═════╝░");
            Console.WriteLine("\n nome do super: ");
            string nomedosuper = Console.ReadLine();
            Console.WriteLine("\n apelido do super: ");
            string apelidodosuper = Console.ReadLine();
            Console.WriteLine("\n data de nascimento do super: ");
            string datadenascimentodosuper = Console.ReadLine();
            Console.WriteLine("\n altura do super: ");
            double alturadosuper = double.Parse(Console.ReadLine());
            Console.WriteLine("\n peso do super: ");
            double pesodosuper = double.Parse(Console.ReadLine());
            Console.WriteLine("\n gênero do super: ");
            string gênerodosuper = Console.ReadLine();
            Console.WriteLine("\n descrição do traje do super: ");
            string descriçãodotrajedodosuper = Console.ReadLine();
            Console.WriteLine("\n habilidades do super: ");
            string habilidadesdosuper = Console.ReadLine();
            Console.WriteLine("\n poderes do super: ");
            string poderesdosuper = Console.ReadLine();
            Console.WriteLine("\n pontos fortes do super: ");
            string pontosfortesdosuper = Console.ReadLine();
            Console.WriteLine("\n fraquezas do super: ");
            string fraquezasdosuper = Console.ReadLine();
            Console.WriteLine("\n inimigos do super: ");
            string inimigosdosuper = Console.ReadLine();
            Console.WriteLine("quantidade de aliados: ");
            double quantidadedealiadosdosuper = double.Parse(Console.ReadLine());
            Console.WriteLine("cadastrado com sucesso!");
            Thread.Sleep(2000);
            Console.Clear();
        }
        static void cadastrodeséries()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░██████╗███████╗██████╗░██╗███████╗░██████╗
██╔════╝██╔════╝██╔══██╗██║██╔════╝██╔════╝
╚█████╗░█████╗░░██████╔╝██║█████╗░░╚█████╗░
░╚═══██╗██╔══╝░░██╔══██╗██║██╔══╝░░░╚═══██╗
██████╔╝███████╗██║░░██║██║███████╗██████╔╝
╚═════╝░╚══════╝╚═╝░░╚═╝╚═╝╚══════╝╚═════╝░");
            string nomedasérie = Console.ReadLine();
            Console.WriteLine("quantidade de temporadas: ");
            int quantidadedetemporadas = int.Parse(Console.ReadLine());
            Console.WriteLine("\n digite o ano da série: ");
            int anodasérie = int.Parse(Console.ReadLine());
            Console.WriteLine("\n personagem principal da série: ");
            string personagemprincipal = Console.ReadLine();
            Console.WriteLine("\n categoria da série : ");
            string categoriadasérie = Console.ReadLine();
            Console.WriteLine("\n classificação da série: ");
            int classificaçãodasérie = int.Parse(Console.ReadLine());
            Console.WriteLine("\n  avaliação da série: ");
            Console.WriteLine("cadastrado com sucesso!");
            Thread.Sleep(2000);
            Console.Clear();
        }
        static void cadastrodelocadoradevhs()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
██╗░░░░░░█████╗░░█████╗░░█████╗░██████╗░░█████╗░██████╗░░█████╗░  ██████╗░███████╗  ██╗░░░██╗██╗░░██╗░██████╗
██║░░░░░██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔══██╗  ██╔══██╗██╔════╝  ██║░░░██║██║░░██║██╔════╝
██║░░░░░██║░░██║██║░░╚═╝███████║██║░░██║██║░░██║██████╔╝███████║  ██║░░██║█████╗░░  ╚██╗░██╔╝███████║╚█████╗░
██║░░░░░██║░░██║██║░░██╗██╔══██║██║░░██║██║░░██║██╔══██╗██╔══██║  ██║░░██║██╔══╝░░  ░╚████╔╝░██╔══██║░╚═══██╗
███████╗╚█████╔╝╚█████╔╝██║░░██║██████╔╝╚█████╔╝██║░░██║██║░░██║  ██████╔╝███████╗  ░░╚██╔╝░░██║░░██║██████╔╝
╚══════╝░╚════╝░░╚════╝░╚═╝░░╚═╝╚═════╝░░╚════╝░╚═╝░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚══════╝  ░░░╚═╝░░░╚═╝░░╚═╝╚═════╝░");
            Console.WriteLine("\n titulo da locadora: ");
            string titulodalocadora = Console.ReadLine();
            Console.WriteLine("\n ano da locadora: ");
            int anodalocadora = int.Parse(Console.ReadLine());
            Console.WriteLine("\n a sua fita está livre ou emprestada?: ");
            string livreouemprestada = Console.ReadLine();
            Console.WriteLine("cadastrado com sucesso!");
            Thread.Sleep(2000);
            Console.Clear();


        }
        static void cadastrodeoficinademecânica()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Console.WriteLine(@"
░█████╗░███████╗██╗░█████╗░██╗███╗░░██╗░█████╗░  ██████╗░███████╗
██╔══██╗██╔════╝██║██╔══██╗██║████╗░██║██╔══██╗  ██╔══██╗██╔════╝
██║░░██║█████╗░░██║██║░░╚═╝██║██╔██╗██║███████║  ██║░░██║█████╗░░
██║░░██║██╔══╝░░██║██║░░██╗██║██║╚████║██╔══██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░░░░██║╚█████╔╝██║██║░╚███║██║░░██║  ██████╔╝███████╗
░╚════╝░╚═╝░░░░░╚═╝░╚════╝░╚═╝╚═╝░░╚══╝╚═╝░░╚═╝  ╚═════╝░╚══════╝

███╗░░░███╗███████╗░█████╗░░█████╗░███╗░░██╗██╗░█████╗░░█████╗░
████╗░████║██╔════╝██╔══██╗██╔══██╗████╗░██║██║██╔══██╗██╔══██╗
██╔████╔██║█████╗░░██║░░╚═╝███████║██╔██╗██║██║██║░░╚═╝███████║
██║╚██╔╝██║██╔══╝░░██║░░██╗██╔══██║██║╚████║██║██║░░██╗██╔══██║
██║░╚═╝░██║███████╗╚█████╔╝██║░░██║██║░╚███║██║╚█████╔╝██║░░██║
╚═╝░░░░░╚═╝╚══════╝░╚════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═╝░╚════╝░╚═╝░░╚═╝");
            Console.WriteLine("\n Ordem de serviço: ");
            string Ordemdeserviço = Console.ReadLine();
            Console.WriteLine("\n:peças ");
            string peças = Console.ReadLine();
            Console.WriteLine("\n funcionários: ");
            string funcionários = Console.ReadLine();
            Console.WriteLine("\n histórico de manutenção");
            string históricodemanutenção = Console.ReadLine();
            Console.WriteLine("\n valor ");
            string valor = Console.ReadLine();
            Console.WriteLine("\n data de agendamento ");
            string datadeagendamento = Console.ReadLine();
            Console.WriteLine("\n nome do cliente ");
            string nomedocliente = Console.ReadLine();
            Console.WriteLine("cadastrado com sucesso!");
            Thread.Sleep(2000);
            Console.Clear();
        }
        static void cadastrodelivros()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██╗░░░░░██╗██╗░░░██╗██████╗░░█████╗░░██████╗
██║░░░░░██║██║░░░██║██╔══██╗██╔══██╗██╔════╝
██║░░░░░██║╚██╗░██╔╝██████╔╝██║░░██║╚█████╗░
██║░░░░░██║░╚████╔╝░██╔══██╗██║░░██║░╚═══██╗
███████╗██║░░╚██╔╝░░██║░░██║╚█████╔╝██████╔╝
╚══════╝╚═╝░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░╚═════╝░");
            Console.WriteLine("Título:");
            string Título = Console.ReadLine();
            Console.WriteLine("Ano");
            string Ano = Console.ReadLine();
            Console.WriteLine("Classificação:");
            string Classificacao = Console.ReadLine();
            Console.WriteLine("quantidade de páginas:");
            string qntpaginas = Console.ReadLine();
            Console.WriteLine("Gênero:");
            string genero = Console.ReadLine();
            Console.WriteLine("Autor:");
            string autor = Console.ReadLine();
            Console.WriteLine("Editora:");
            string editora = Console.ReadLine();
        }
        static void cadastroderestaurante()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

██████╗░███████╗░██████╗████████╗░█████╗░██╗░░░██╗██████╗░░█████╗░███╗░░██╗████████╗███████╗
██╔══██╗██╔════╝██╔════╝╚══██╔══╝██╔══██╗██║░░░██║██╔══██╗██╔══██╗████╗░██║╚══██╔══╝██╔════╝
██████╔╝█████╗░░╚█████╗░░░░██║░░░███████║██║░░░██║██████╔╝███████║██╔██╗██║░░░██║░░░█████╗░░
██╔══██╗██╔══╝░░░╚═══██╗░░░██║░░░██╔══██║██║░░░██║██╔══██╗██╔══██║██║╚████║░░░██║░░░██╔══╝░░
██║░░██║███████╗██████╔╝░░░██║░░░██║░░██║╚██████╔╝██║░░██║██║░░██║██║░╚███║░░░██║░░░███████╗
╚═╝░░╚═╝╚══════╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚═════╝░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░░╚══╝░░░╚═╝░░░╚══════╝");
            Console.WriteLine("Nome:");
            string Nome = Console.ReadLine();
            Console.WriteLine("Preço:");
            string preço = Console.ReadLine();
            Console.WriteLine("Ingredientes:");
            string Ingrediente = Console.ReadLine();
            Console.WriteLine("Descrição:");
            string descrição = Console.ReadLine();

        }
        static void cadastrodejogos()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.DarkBlue;

            Console.WriteLine(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░  ██████╗░███████╗
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗  ██╔══██╗██╔════╝
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝██║░░██║  ██║░░██║█████╗░░
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██║░░██║  ██║░░██║██╔══╝░░
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║╚█████╔╝  ██████╔╝███████╗
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝░╚════╝░  ╚═════╝░╚══════╝

░░░░░██╗░█████╗░░██████╗░░█████╗░░██████╗
░░░░░██║██╔══██╗██╔════╝░██╔══██╗██╔════╝
░░░░░██║██║░░██║██║░░██╗░██║░░██║╚█████╗░
██╗░░██║██║░░██║██║░░╚██╗██║░░██║░╚═══██╗
╚█████╔╝╚█████╔╝╚██████╔╝╚█████╔╝██████╔╝
░╚════╝░░╚════╝░░╚═════╝░░╚════╝░╚═════╝░");

            Console.ResetColor();
            Console.WriteLine("\nTítulo");
            string titulo = Console.ReadLine();
            Console.WriteLine("\nano");
            int ano = int.Parse(Console.ReadLine());
            Console.WriteLine("\npreço");
            double preco = double.Parse(Console.ReadLine());
            Console.WriteLine("\ndesenvolvedora");
            string dev = Console.ReadLine();
            Console.WriteLine("\navaliação");
            double avaliacao = double.Parse(Console.ReadLine());
            Console.WriteLine("\nclassificação");
            string classificacao = Console.ReadLine();
            Console.WriteLine("\nplataforma");
            string plataforma = Console.ReadLine();
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Jogo Cadastrado com sucesso!");
            Console.ResetColor();

        }
        static void cadastroMusicas()

        {

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Cadastro de Músicas");
            Console.ResetColor();
            Console.WriteLine("\ndata de criação");
            string data = Console.ReadLine();
            Console.WriteLine("\nnome da playlist");
            string nome = Console.ReadLine();
            Console.WriteLine("\nquantidade de músicas");
            int qtd = int.Parse(Console.ReadLine());
            Console.WriteLine("\ncadastro das músicas (lista)");
            string lista = Console.ReadLine();
            Console.WriteLine("\nartista mais ouvida");
            string artista = Console.ReadLine();
            Console.WriteLine("\nquantidade de música desse artista");
            int qtdArt = int.Parse(Console.ReadLine());
            Console.WriteLine("\npublica ou privada (P/V)");
            string pub = Console.ReadLine();
            Console.WriteLine("\nduração total em minutos");
            double dur = double.Parse(Console.ReadLine());
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Playlist Cadastrada com sucesso!");
            Console.ResetColor();

        }
        static void sair()
        {


            Console.Clear(); Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine(@"
████████╗░█████╗░██╗░░██╗░█████╗░██╗░░░██╗
╚══██╔══╝██╔══██╗██║░░██║██╔══██╗██║░░░██║
░░░██║░░░██║░░╚═╝███████║███████║██║░░░██║
░░░██║░░░██║░░██╗██╔══██║██╔══██║██║░░░██║
░░░██║░░░╚█████╔╝██║░░██║██║░░██║╚██████╔╝
░░░╚═╝░░░░╚════╝░╚═╝░░╚═╝╚═╝░░╚═╝░╚═════╝░");
            Console.ResetColor();
            Console.WriteLine("\nAté mais, Volte Sempre");
            Thread.Sleep(500);
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}