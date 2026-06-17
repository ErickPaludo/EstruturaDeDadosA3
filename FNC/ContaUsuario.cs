
namespace ProjetoA3
{
    public class ContaUsuario : IEntidade
    {
        public int IdConta { get;  set; }
        public string IdUsuario { get; set; }

        public int Id { get; set; }
        public int id => Id;

    }
}
