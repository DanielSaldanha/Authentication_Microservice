namespace Authentication_Microservice.Model
{
    public class User
    {
        public int Id { get; set; } // Esta propriedade é a chave primária
        public string? nome { get; set; }
        public string? senhas { get; set; }
    }
}
