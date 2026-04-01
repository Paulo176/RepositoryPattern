namespace RepositoryPattern.Service
{
    public class HomeService : IHomeInterface
    {
        public string RetornaString()
        {
            return "Olá acessou o serviço!";
        }
    }
}
