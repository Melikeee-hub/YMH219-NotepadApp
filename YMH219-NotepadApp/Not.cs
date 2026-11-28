using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; } = string.Empty;
        public string Icerik { get; set; } = string.Empty;
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;
        public DateTime DuzenlenmeTarihi { get; set; } = DateTime.Now;

        public override string ToString()
        {
            return $"{Baslik} ({DuzenlenmeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}