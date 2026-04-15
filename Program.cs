Console.Write("Perfil(Professor ou Aluno): ");
string perfil = Console.ReadLine();

Console.Write("Esta no horário de aula? (true/false): ");
bool estaNoHorario = bool.Parse(Console.ReadLine());

if(perfil == "Professor" || (perfil == "Aluno" && estaNoHorario == true))
{
    Console.WriteLine("\n ACESSO LIBERADO");
}
else
{
    Console.WriteLine("\n ACESSO NEGADO");
}