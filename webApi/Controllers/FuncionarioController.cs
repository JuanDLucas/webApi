using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using webApi.Application.ViewModel;
using webApi.Domain.Models;

namespace webApi.Controllers
{
    [ApiController]
    [Route("api/v1/funcionario")]
    public class FuncionarioController : ControllerBase
    {
        private readonly IFuncionarioRepository _funcionarioRepository;
        private readonly ILogger<FuncionarioController> _logger;

        public FuncionarioController(IFuncionarioRepository funcionarioRepository, ILogger<FuncionarioController> logger)
        {
            _funcionarioRepository = funcionarioRepository ?? throw new ArgumentNullException(nameof(funcionarioRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [Authorize]
        [HttpPost]
        public IActionResult Add([FromForm] FuncionarioViewModel funcionarioView)
        {
            var filePath = Path.Combine("Storage", funcionarioView.foto.FileName);
            using Stream fileStream = new FileStream(filePath, FileMode.Create);
            funcionarioView.foto.CopyTo(fileStream);

            var funcionario = new Funcionario(funcionarioView.nome, funcionarioView.idade, filePath);
            _funcionarioRepository.Add(funcionario);
            return Ok();
        }

        [Authorize]
        [HttpPost]
        [Route("{id}/download")]
        public IActionResult DownloadFoto(int id)
        {
            var funcionario = _funcionarioRepository.Get(id);

            var dataBytes = System.IO.File.ReadAllBytes(funcionario.foto);
            return File(dataBytes, "image/jpg");
        }

        [HttpGet]
        public IActionResult Get(int pageNumber, int pageQuantity)
        {
            var funcionarios = _funcionarioRepository.Get(pageNumber, pageQuantity);

            return Ok(funcionarios);
        }
    }
}
