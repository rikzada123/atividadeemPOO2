using System;

public class Aluno
{
    public int matricula;
    public string nome;
    public int idade;
}
public class Professor
{
    public double codigo;
    public string nome;
    public string formacao;
}

public class Disciplina
{
    public double codigo;
    public string nome;
    public double cargaHoraria;
}

public class Notas
{
    public double nota1;
    public double nota2;
    public double nota3;
}

public class Boletim
{
    public string aluno;
    public string professor;
    public string disciplina;
    public double notas;
}
class Program
{
    static void Main()
    {
        Aluno aluno = new Aluno();
        Professor professor = new Professor();
        Disciplina disciplina = new Disciplina();
        Notas notas = new Notas();
        Boletim boletim = new Boletim();

        aluno.matricula = 049924;
        aluno.nome = "Henrique";
        aluno.idade = 19;

        professor.codigo = 001;
        professor.nome = "Robinson";
        professor.formacao = "Professor";

        disciplina.codigo = 002;
        disciplina.nome = "Programação Orientada a Objetos";
        disciplina.cargaHoraria = 20;

        Console.Write("Qual o valor da Primeira Nota: ");
        notas.nota1 = double.Parse(Console.ReadLine());
        
        Console.Write("Qual o valor da Segunda Nota: ");
        notas.nota2 = double.Parse(Console.ReadLine());

        Console.Write("Qual o valor da Terceira Nota: ");
        notas.nota3 = double.Parse(Console.ReadLine());

        boletim.aluno = aluno.nome;
        boletim.professor = professor.nome;
        boletim.disciplina = disciplina.nome;
        boletim.notas = 0;

        double media = (notas.nota1 + notas.nota2 + notas.nota3)/3;

        System.Console.WriteLine("Aluno: " + aluno.nome);
        System.Console.WriteLine("Disciplina: " + disciplina.nome);
        System.Console.WriteLine("Professor: " +professor.nome);
        System.Console.WriteLine(" ");
        System.Console.WriteLine("Nota 1: " + notas.nota1);
        System.Console.WriteLine("Nota 2: " + notas.nota2);
        System.Console.WriteLine("Nota 3: " + notas.nota3);
        System.Console.WriteLine(" ");
        System.Console.WriteLine("Media: " +media);
        if (media >= 7)
        {
            System.Console.WriteLine("Situação: Aprovado");
        }
        else
        {
            System.Console.WriteLine("Situação: Reprovado");
        }

    }
}