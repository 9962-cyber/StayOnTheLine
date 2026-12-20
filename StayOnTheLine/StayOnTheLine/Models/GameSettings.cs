using System;

namespace StayOnTheLine.Models
{
    public enum TextSpeed
    {
        Slow = 0,
        Standard = 1,
        Instant = 2
    }

    public class GameSettings
    {
        public int MasterVolume { get; set; } = 80;
        public int AmbientVolume { get; set; } = 75;
        public int SfxVolume { get; set; } = 85;
        public bool IsMuted { get; set; } = false;
        public TextSpeed PrintSpeed { get; set; } = TextSpeed.Standard;
        public DateTime LastModifiedUtc { get; set; } = DateTime.UtcNow;

        public GameSettings()
        {
        }

        public GameSettings(int master, int ambient, int sfx, bool muted, TextSpeed speed)
        {
            MasterVolume = Math.Clamp(master, 0, 100);
            AmbientVolume = Math.Clamp(ambient, 0, 100);
            SfxVolume = Math.Clamp(sfx, 0, 100);
            IsMuted = muted;
            PrintSpeed = speed;
            LastModifiedUtc = DateTime.UtcNow;
        }

        public int GetDelayPerCharacterMs() => PrintSpeed switch
        {
            TextSpeed.Slow => 65,
            TextSpeed.Standard => 30,
            TextSpeed.Instant => 0,
            _ => 30
        };
    }
}
