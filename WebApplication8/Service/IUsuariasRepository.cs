using System.Collections.Generic;
using WebApplication8.Models;

namespace WebApplication8.Service
{
    public interface IUsuariasRepository
    {
        List<Usuarias> ConsultaTodos { get; }
    }
}