using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public class NotDeposu
    {
        private readonly string _dosyaYolu;

        public NotDeposu(string dosyaYolu = "notlar.json")
        {
            _dosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dosyaYolu);
        }

        public List<Not> Yukle(out string? uyariMesaji)
        {
            uyariMesaji = null;

            try
            {
                if (!File.Exists(_dosyaYolu))
                {
                    return new List<Not>();
                }

                string json = File.ReadAllText(_dosyaYolu);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<Not>();
                }

                var notlar = JsonSerializer.Deserialize<List<Not>>(json);
                return notlar ?? new List<Not>();
            }
            catch (JsonException)
            {
                uyariMesaji = "Kayıtlı not dosyası bozuk olduğu için boş liste ile başlandı.";
                return new List<Not>();
            }
            catch (IOException ex)
            {
                uyariMesaji = $"Dosya okunurken hata oluştu: {ex.Message}";
                return new List<Not>();
            }
        }

        public bool Kaydet(List<Not> notlar, out string? hataMesaji)
        {
            hataMesaji = null;

            try
            {
                var secenekler = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(notlar, secenekler);
                File.WriteAllText(_dosyaYolu, json);
                return true;
            }
            catch (IOException ex)
            {
                hataMesaji = $"Notlar kaydedilemedi: {ex.Message}";
                return false;
            }
        }

        public bool TxtDisaAktar(Not seciliNot, string hedefDosyaYolu, out string? hataMesaji)
        {
            hataMesaji = null;

            try
            {
                string metin =
                    $"Başlık: {seciliNot.Baslik}{Environment.NewLine}" +
                    $"Oluşturulma: {seciliNot.OlusturulmaTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
                    $"Son Düzenleme: {seciliNot.DuzenlenmeTarihi:dd.MM.yyyy HH:mm}{Environment.NewLine}" +
                    $"----------------------------------------{Environment.NewLine}" +
                    $"{seciliNot.Icerik}";

                File.WriteAllText(hedefDosyaYolu, metin);
                return true;
            }
            catch (IOException ex)
            {
                hataMesaji = $".txt dışa aktarma hatası: {ex.Message}";
                return false;
            }
        }
    }
}