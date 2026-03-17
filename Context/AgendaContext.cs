using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CRUD.Entities;
using Microsoft.EntityFrameworkCore; // pacote instalado 

namespace CRUD.Context
{
    public class AgendaContext : DbContext // uma herança 
    {
     public AgendaContext(DbContextOptions<AgendaContext> options) : base(options)
        {
            // constructor 

        }

        // uma propriedade que refere a entidade, que é uma classe no programa e uma tabela no banco. 


        public DbSet<Contato> Contatos{ get; set; } 
    }
}