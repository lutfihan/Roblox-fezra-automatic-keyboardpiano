using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace FezraKeyboardPiano
{
    public static class SongPersistence
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "custom_songs.json");

        public static List<SongPreset> LoadCustomSongs()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    return new List<SongPreset>();
                }

                string json = File.ReadAllText(FilePath);
                var list = JsonSerializer.Deserialize<List<SongPreset>>(json);
                return list ?? new List<SongPreset>();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Özel şarkılar yüklenirken hata oluştu: " + ex.Message);
                return new List<SongPreset>();
            }
        }

        public static void SaveCustomSongs(List<SongPreset> songs)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(songs, options);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Özel şarkılar kaydedilirken hata oluştu: " + ex.Message);
            }
        }
    }
}
