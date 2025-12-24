using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace WebApplication8.Models
{
    public class PruebasContext : DbContext
    {
        public PruebasContext()
            : base("conexion") { }
        
        public virtual DbSet<Usuarias> Conexion { get; set; }
        public IEnumerable<object> Usuarias { get; internal set; }

        public PruebasContext(DbSet<Usuarias> conexion)
        {
            Conexion = conexion;
        }
    }
   
    
    }
