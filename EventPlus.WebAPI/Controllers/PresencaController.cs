using EventPlu.WebAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EventPlus.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PresencaController : ControllerBase
{
    private IPresencaRepository _presencaRepository;
    public PresencaController(IPresencaRepository presencaRepository)
    {
        _presencaRepository = presencaRepository;
    }



    /// <summary>
    /// Ednpoint da api que retorna uma presenca por id
    /// </summary>
    /// <param name="id">id da presenca a ser buscada</param>
    /// <returns>conde 200 a presenca buscada</returns>
    [HttpGet("{id}")]
    public IActionResult BuscaPorId(Guid id)
    {
        try
        {
            return Ok(_presencaRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }


    /// <summary>
    /// Ednpoit da api que retorna uma lista de presenca de um usuario especifico
    /// </summary>
    /// <param name="idUsuario">id do usuario para filtragem</param>
    /// <returns>lista de presencas filtrada pelo usuario</returns>

    [HttpGet("Listarminhas/{idUsuario}")]
    public IActionResult BuscarPorUsuario(Guid idUsuario)
    {
    try
	{	        
		return Ok(_presencaRepository.ListarMinhas(idUsuario));
	}
	catch (Exception e)
	{
    return BadRequest(e.Message);
        }

    }
}
