class Consulta
{
    public string NomePaciente;
    public string NomeMedico;
    public DateTime DataConsulta;

    public Consulta(string nomePaciente, string nomeMedico, DateTime dataConsulta)
    {
        NomePaciente = nomePaciente;
        NomeMedico = nomeMedico;
        DataConsulta = dataConsulta;
    }
    public void Reagendar(DateTime novaData)
    {
        if(novaData != DataConsulta)
        {
            DataConsulta = novaData;
            Console.WriteLine($"A nova data da Consulta: {DataConsulta}");
        }
        else
        {
            Console.WriteLine("Não foi possivel atualizar a data da consulta");
        }
    }
    public void ExibirResumo()
    {
        Console.WriteLine(NomePaciente);
        Console.WriteLine(NomeMedico);
        Console.WriteLine(DataConsulta);
    }
}
