namespace APIReniao.models
{
    public class Reuniao
    {
        public Guid Id { get; set; }
        public string Titulo {  get; set; }
        public string Descricao {  get; set; }
        public DateTime DataReuniao { get; set; } 
        public User CriadorId {  get; set; }
        public string Status { get; set; }

    }
}
