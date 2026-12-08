using trabajo_Final_turnero.Models;

public interface IMedicorepositorio
{
    Task<List<Medico>> Getmedicos();
    Task<Medico?> Getmedico(int id);
    Task Addmedico(Medico medico);
    Task Updatemedico(Medico medico);
    Task Deletemedico(Medico medico);
    
}