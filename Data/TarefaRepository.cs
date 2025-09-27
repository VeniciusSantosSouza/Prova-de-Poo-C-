using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Agenda.Models;

namespace Agenda.Data
{
    public static class TarefaRepository
    {
        public static List<Tarefa> Tarefas { get; } = new List<Tarefa>();
    }
}
