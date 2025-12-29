using System.Globalization;

namespace APIReniao.models
{
    public class Participante
    {
        public Guid Id { get; set; }
        public string ReuniaoId {  get; set; }
        public string Email { get; set; }
        public bool Presente { get; set; }
    }
}
