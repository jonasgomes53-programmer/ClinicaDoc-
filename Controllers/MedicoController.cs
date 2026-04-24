using ClinicaDocMais.Data;
using ClinicaDocMais.Models;
using ClinicaDocMais.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ClinicaDocMais.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class MedicoController : ControllerBase
    {
        private readonly ClinicaContext _context;

        public MedicoController(ClinicaContext context)
        {
            _context = context;
        }

        [HttpPost("cadastroMedico")]
        public async Task<IActionResult> cadastrarMedico([FromBody] MedicoModel medico)
        {
            try
            {
                _context.Add(medico);
                await _context.SaveChangesAsync();
                return Ok($"Médico {medico.nome} criado com Sucesso.");
            }
            catch (Exception ex)
            {
                return BadRequest("Erro Inesperado" + ex.Message);
            }
            
           
        }


        //editar médico
        [HttpPut("editarMedico/{crm}")]
        public async Task<IActionResult> editarMedico([FromBody] MedicoModel medicoEditado, string crm)
        {
            try
            {
                _context.Medicos.Update(medicoEditado);
                await _context.SaveChangesAsync();
                return Ok($"Médico {medicoEditado.nome} editado com sucesso.");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
            //ou ele recebe um null caso dê errado
        

        //buscar médico
        [HttpGet("buscaMedico/{id}")]
        public async Task<IActionResult> buscarMedico(string crm)
        {
            try
            {
                MedicoModel? medicoEncontrado = await _context.Medicos.FindAsync(crm);
                return Ok(medicoEncontrado);
            }
            catch (Exception ex)
            {
                return BadRequest("Médico não encontrado: " + ex.Message);
            }

        }

        //excluir médico
        [HttpDelete("deletarMedico/{crm}")]
        public async Task<IActionResult> deletarMedico([FromBody] MedicoModel medico, string crm)
        {
            try
            {
                //se o médico existir no meu banco de dados, eu deleto, caso contrario eu retorno um erro
                MedicoModel? medicoEncontrado = await _context.Medicos.FindAsync(crm);

                if (medicoEncontrado != null)
                {
                    _context.Medicos.Remove(medicoEncontrado);
                    await _context.SaveChangesAsync();
                    return NoContent();
                }
                else
                {
                    throw new Exception($"Médico de CRM: {crm} não existe.");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Erro. " + ex.Message);
            }
        }
    }
}



