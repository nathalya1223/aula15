using Microsoft.AspNetCore.Mvc;

namespace aulahoje15.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ContatoController : ControllerBase
    {
        private readonly AgendaContext _context;

        public ContatoController(AgendaContext context)
        {
            _context = context;
        }

        //post
        [HttpPost("CriarContato")]
        public IActionResult Create(Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);
        }

        //get
        [HttpGet("ListarContatos")]
        public IActionResult GetAll()
        {
            var contatos = _context.Contatos.ToList();
            return Ok(contatos);
        }
    }
}
