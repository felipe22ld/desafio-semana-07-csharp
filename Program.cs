Console.Clear();
Console.WriteLine("Digite seu nome e notas para verifcar seu status");
// Console.ReadLine();

Console.Write("Digite seu nome:");
var nome = Console.ReadLine();
Console.Clear();

Console.Write("Digite sua primeira nota:");
int nota1 = int.Parse(Console.ReadLine());
Console.Clear();

Console.Write("Digite sua segunda nota:");
int nota2 = int.Parse(Console.ReadLine());
Console.Clear();

RetornoAprovacao(nome, nota1, nota2);


void RetornoAprovacao(string nome, int nota1, int nota2)
{
    int media = (nota1 + nota2) / 2;
    switch (media)
    {
        case >= 7:
            Console.WriteLine($"{nome}, você está APROVADO!");
            break;

        case >= 5:
            Console.WriteLine($"{nome}, você está em RECUPERAÇÃO.");
            break;

        default:
            Console.WriteLine($"{nome}, você está REPROVADO.");
            break;
    }

}

ProximoExercicio();

Console.Write("Qual produto deseja verificar:");
var produto = Console.ReadLine();

Console.Write("Qual quantidade do produto atual:");
var quantidade = int.Parse(Console.ReadLine());

VerificarEstoque(produto, quantidade);

void VerificarEstoque(string produto, int quantidade)
{
    if (quantidade > 10)
    {
        Console.WriteLine($" A quantidade de {produto} é OK.");
    }
    else if (quantidade >= 5)
    {
        Console.WriteLine($" A quantidade de {produto} é Baixa.");
    }
    else if (quantidade < 5)
    {
        Console.WriteLine($" A quantidade de {produto} é Crítica.");
    }
}

ProximoExercicio();

Fila();

void Fila()
{
    var fila = new Queue<string>();

    fila.Enqueue("Maria");
    fila.Enqueue("João");
    fila.Enqueue("Pedro");

    var paciente = fila.Dequeue();
    Console.WriteLine($"{paciente} acabou de ser atendida");
    Console.WriteLine();
    foreach (var item in fila)
    {
        Console.WriteLine($"{item} ainda estão na fila de espera");
    }
}

ProximoExercicio();

Pilha();

void Pilha()
{
    Stack<string> pilha = new Stack<string>();

    pilha.Push("Home");
    pilha.Push("Produtos");
    pilha.Push("Carrinho");

    Console.WriteLine("Página atual: " + pilha.Peek());

    Console.WriteLine("Usuário clicou em Voltar:");

    pilha.Pop();
    Console.WriteLine("Página atual: " + pilha.Peek());

    pilha.Pop();
    Console.WriteLine("Página atual: " + pilha.Peek());
}


ProximoExercicio();

FazerLogin();

void FazerLogin()
{
    Console.WriteLine("Insira seu usuário");
    var user = Console.ReadLine();
    Console.Clear();

    Console.WriteLine("Insira sua senha");
    var senha = Console.ReadLine();
    Console.Clear();

    if (user == "admin" && senha == "123456")
    {
        Console.WriteLine("Login efetuado com sucesso!");
    }
    else
    {
        Console.WriteLine("Senha ou usuário incorretos!");
        FazerLogin();
    }
}


ProximoExercicio();

Dicionario();

void Dicionario()
{
    var dicionario = new Dictionary<int, string>();

    dicionario.Add(80, "Mouse");
    dicionario.Add(120, "Teclado");
    dicionario.Add(900, "Monitor");

    Console.Write("Digite o nome do produto: ");
    string produto = Console.ReadLine();

    bool encontrado = false;

    foreach (var item in dicionario)
    {
        if (produto == item.Value)
        {
            Console.WriteLine($"Preço: R$ {item.Key}");
            encontrado = true;
            break;
        }
    }

    if (!encontrado)
    {
        Console.WriteLine("Produto não encontrado.");
        Dicionario();
    }
}

ProximoExercicio();

ControleDeGastos();

void ControleDeGastos()
{
    List<int> valores = new List<int>()
    {
        150,
        250,
        400,
        80
    };

    int total = 0;

    foreach (int valor in valores)
    {
        total += valor;
    }

    double media = total / valores.Count;

    Console.WriteLine($"Total gasto: R$ {total}");
    Console.WriteLine($"Média de gastos: R$ {media:F2}");

    if (media > 200)
    {
        Console.WriteLine("Gastos elevados");
    }
    else
    {
        Console.WriteLine("Gastos controlados");
    }
}

void ProximoExercicio()
{
    Console.WriteLine();
    Console.WriteLine("Pressione ENTER para continuar...");
    Console.ReadLine();
    Console.Clear();
}