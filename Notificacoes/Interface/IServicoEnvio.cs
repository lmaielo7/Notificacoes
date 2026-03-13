using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Notificacoes.Interface
{
    public interface IServicoEnvio
    {
        bool ProcessarEnvio(string destinario, string titulo, string conteudo);
    }
}
