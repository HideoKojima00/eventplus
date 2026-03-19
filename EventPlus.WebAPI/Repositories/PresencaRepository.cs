using EventPlu.WebAPI.BdContextEvent;
using EventPlu.WebAPI.Interfaces;
using EventPlu.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPlu.WebAPI.Repositories;

public class PresencaRepository : IPresencaRepository
{
    private readonly EventContext _eventContext;
    private object?[]? IdPresencaEvento;

    public PresencaRepository(EventContext eventContext)
    {
        _eventContext = eventContext;
    }

    public void Atualizar(Guid id)
    {
        var presencaBuscada = _eventContext.Presencas.Find
            (IdPresencaEvento);
        if (presencaBuscada != null)
        {
            presencaBuscada.Situacao = !presencaBuscada.Situacao;
            _eventContext.SaveChanges();
        }
    }

    public Presenca BuscarPorId(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Deletar(Guid id)
    {
        throw new NotImplementedException();
    }

    public void Inscrever(Presenca Inscricao)
    {
        throw new NotImplementedException();
    }

    public List<Presenca> Listar()
    {
        throw new NotImplementedException();
    }


    /// <summary>
    /// Lista a presenca de um usuario especifico
    /// </summary>
    /// <param name="idUsuario">Id do usuario para filtragem</param>
    /// <returns>Lista de presencas de um usuario especifico</returns>
    public List<Presenca> ListarMinhas(Guid idUsuario)
    {
        return _eventContext.Presencas
            .Include(p => p.IdEventoNavigation)
            .ThenInclude(e => e.IdInstituicaoNavigation)
            .Where(p => p.IdUsuario == idUsuario)
            .ToList();
    }

}
