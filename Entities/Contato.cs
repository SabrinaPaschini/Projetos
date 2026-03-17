using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CRUD.Entities
{
    public class Contato
    {
        public int Id { get; set; }   // chave primária

        public string Nome { get; set; }

        public string Telefone { get; set; }

        public string Email { get; set; }
    }
}