// See https://aka.ms/new-console-template for more information
//Exercício 1//
double nota1, nota2, media;
Console.Write("Digite a primeira nota:");
nota1 = double.Parse(Console.ReadLine());
Console.Write("Digite a segunda nota:");
nota2 = double.Parse(Console.ReadLine());

media = (nota1 * 2 + nota2 * 3) / (2 + 3);
Console.WriteLine("A média ponderada é:" + media);

Console.ReadKey();

//Exercício 2//
int preco;
double novoPreco;
Console.Write("Digite o preço do produto:");
preco = int.Parse(Console.ReadLine());
novoPreco = preco - (preco * 0.10); // novoPreco=preco * 0.9 fez o contrário, se é 10% sobre o valor total ele cobra 90%
Console.WriteLine("O novo preco é: {0}", novoPreco);
Console.ReadKey();

//Para entregar no canvas//
int salario;
double novoSalario, aumento;
Console.Write("Digite o salário atual:");
salario = int.Parse(Console.ReadLine());
novoSalario = salario * 1.15;
aumento = novoSalario - salario;
Console.WriteLine("O novo salário é: {0}", novoSalario);
Console.WriteLine("O aumento é: {0}", aumento);
Console.ReadKey();

double km;
double litros, consumo;

Console.Write("Digite a distância percorrida por um carro:");
km = double.Parse(Console.ReadLine());
Console.Write("Digite a quantidade de combustível gasta:");
litros = double.Parse(Console.ReadLine());
consumo = km / litros;
Console.WriteLine("Você percorreu: {0}", consumo);
Console.ReadKey();


double salariofixo, comissao, valortotal, salariofinal;

Console.Write("Digite o salário fixo do vendedor:");
salariofixo = double.Parse(Console.ReadLine());
Console.Write("Digite o valor total as vendas realizadas no mês:");
valortotal = double.Parse(Console.ReadLine());
comissao = valortotal * 0.05;
salariofinal = salariofixo + (valortotal * 0.05);
Console.WriteLine("O valor da comissão é: {0}", comissao);
Console.WriteLine("O salário final do vendedor é: {0:C}", salariofinal);
Console.ReadKey();


int salario, n200, n100, n50, n20, n10, n5, n2, n1, min;

Console.Write("Digite o salário:");
salario = int.Parse(Console.ReadLine());

n200 = salario/200;
n100 = (salario % 200) /100;
n50 = ((salario % 200) % 100) /50;
n20 = (((salario % 200) % 100) %50) /20;
n10 = ((((salario % 200) % 100) %50) %20) /10;
n5 = (((((salario % 200) %100) %50) %20) %10) /5;
n2 = ((((((salario % 200) %100) %50) %20) %10) %5) /2;
n1 = (((((((salario % 200) %100) %50) %20) %10) %5) %2) /1;

Console.WriteLine($"{n200} de 200, {n100} de 100, {n50} de 50, {n20} de 20, {n10} de 10, {n5} de 5, {n2} de 2, {n1} de 1 real");
Console.ReadKey();
 
 
 int semacidentes, ano, mes, dias;
 Console.Write("Digite a quantidade de dias sem acidente:");
 semacidentes = int.Parse(Console.ReadLine());

 ano = semacidentes/365;
 mes = (semacidentes % 365)/30;
 dias = ((semacidentes % 365) %30 )/1; 

 Console.WriteLine($"{ano} ano, {mes} mês, {dias} dias ");
 Console.ReadKey();




