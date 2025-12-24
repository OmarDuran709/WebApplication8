using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using WebApplication8.Models;

namespace WebApplication8.Service
{
    public class UsuariasRepository
    {
        public PruebasContext context = new PruebasContext();
        public List<Usuarias> ConsultaTodos
        {
            get
            {
                List<Usuarias> list = new List<Usuarias>();
                try
                {
                    // Corregido: Usar context.Conexion en lugar de context.Usuarias
                    System.Linq.Expressions.Expression<Func<Usuarias, bool>> predicate = x => x.Estado == "true";
                    list = context.Conexion.Where(predicate).ToList();
                }
                catch (Exception ex)
                {
                    // Manejo de excepción (puedes registrar el error o lanzar una excepción personalizada)
                }
                return list;
            }
        }

        public Usuarias ObtenerDato(int id)
        {
            Usuarias usuaria = new Usuarias();

            try
            {
                // Corregido: usar context.Conexion y comparar con el parámetro id
                usuaria = context.Conexion.Where(x => x.Id == id).FirstOrDefault();
            }
            catch (Exception ex)
            {
                // Manejo de excepción (puedes registrar el error o lanzar una excepción personalizada)
            }
            return usuaria;
        }
    }
}