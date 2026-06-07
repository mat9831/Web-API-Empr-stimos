using ConsignadoApi.Data;
using ConsignadoApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ConsignadoApi.Controllers

// Controller para gerenciar propostas de crédito pessoal
    {
    [ApiController]
    [Route("api/[controller]")]

    // O controller é responsável por criar, consultar e deletar propostas de crédito pessoal
    public class PropostaController : ControllerBase
    {
        private readonly AppDbContext _context;

        // Injeção de dependência do contexto do banco de dados
        public PropostaController (AppDbContext context)
        {
            _context = context;
        }

        // POST - Inserir nova proposta
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpPost("criar")]
        public async Task<IActionResult> CriarProposta([FromBody] PropostaCreditoPessoal proposta)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            proposta.DataCriacao = DateTime.Now;
            proposta.Status = "Pendente";

            _context.PropostasCreditoPessoal.Add(proposta);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Consultar), proposta);
        }

        // GET - Consultar pelo ID ou CPF via body
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpGet("consultar")]

        // O método de consulta permite buscar propostas por ID ou CPF, utilizando um objeto de filtro
        // enviado no corpo da requisição
        public async Task<IActionResult> Consultar([FromBody] ConsultaPropostaRequest filtro)
        {
            if (filtro.Id == null && string.IsNullOrEmpty(filtro.CPF))
                return BadRequest(new { message = "Informe o ID ou o CPF para consultar." });

            IQueryable<PropostaCreditoPessoal> query = _context.PropostasCreditoPessoal;

            if (filtro.Id.HasValue)
                query = query.Where(p => p.Id == filtro.Id.Value);

            if (!string.IsNullOrEmpty(filtro.CPF))
                query = query.Where(p => p.CPF == filtro.CPF);

            var propostas = await query.ToListAsync();

            if (!propostas.Any())
                return NotFound(new { message = "Nenhuma proposta encontrada." });

            return Ok(propostas);
        }

        // DELETE - Deletar por ID via body
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [HttpDelete("deletar")]

        // O método de deleção permite remover uma proposta pelo ID, utilizando um objeto de requisição enviado no corpo
        public async Task<IActionResult> DeletarProposta([FromBody] DeletarPropostaRequest request)
        {
            if (request.Id <= 0)
                return BadRequest(new { message = "Informe um ID válido." });

            var proposta = await _context.PropostasCreditoPessoal.FindAsync(request.Id);

            if (proposta == null)
                return NotFound(new { message = "Proposta não encontrada." });

            _context.PropostasCreditoPessoal.Remove(proposta);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Proposta {request.Id} deletada com sucesso." });
        }
    }
}