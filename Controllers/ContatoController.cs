using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CRUD.Entities;
using Microsoft.AspNetCore.Mvc;
using CRUD.Context; 

namespace CRUD.Controllers
{
     [ApiController]
     [Route("api/[controller]")]

    public class ContatoController : ControllerBase
    {

        private readonly AgendaContext _context; 
        public ContatoController(AgendaContext context) // onde permite acessar o banco de dados.  
        {                                                 // tenho uma propriedade q chama _context, da agenda context,  onde eu recebendo no constructor, e passo os valores para ele. 
            _context = context; 
        }   //constructor (o que eu recebo é sem _, e o que está na minha classe é o sem o _ ) isso se chama, injeção de dependencia. 

        [HttpPost] // envio de dados 
        public IActionResult Create(Contato contato) // criando um metodo aqui, que recebe como parametro um contato 
        {
            _context.Add(contato);       // IActionResult = retorna um resultado HTTP. 
            _context.SaveChanges();
            return Ok(contato);
        }


        [HttpGet("{id}")] // vou receber o id 
        public IActionResult ObterPorId(int id)
        {
            var contato = _context.Contatos.Find(id); 

            if(contato == null)
            {
                return NotFound(); 
                
            }
                return Ok(contato);
        }


        [HttpGet("ObterPorNome")]
        public IActionResult ObterPorNome(string nome)
        {
            var contatos = _context.Contatos.Where(x=> x.Nome.Contains(nome)); // em todos as requisições chamar o _context, chamar sempre o saveChanges(), senao nao atualiza o banco. 

            return Ok(contatos); // verifica se foi sucesso ou nao. 
        }





        [HttpPut("{id}")] 
        public IActionResult AtualizaContato(int id, Contato contato) // metodo atualizar, recebe um id e recebe um contato tambem. 
        {
            var contatoBanco = _context.Contatos.Find(id);

            if(contato == null) // validação simples 
            {
                return NotFound(); 
            }

            contatoBanco.Nome = contato.Nome; // se nao for nulo, esse contatoBanco é o contato que está no banco de dados, e substituio pelo contato que esta no parametro da requisição. 
            contato.Telefone = contato.Telefone; 
            

            _context. Contatos.Update(contatoBanco); // atualizar o contato que encontrou. 
            _context.SaveChanges(); 

            return Ok(contatoBanco); 
        }


        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {

            var contatoBanco = _context.Contatos.Find(id); 

            if(contatoBanco == null)
            {
                return NotFound(); 
            }

            _context.Contatos.Remove(contatoBanco);
            _context.SaveChanges(); 

            return NoContent();
        }
    }
}