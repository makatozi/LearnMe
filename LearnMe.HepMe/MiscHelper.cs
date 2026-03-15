using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Synthesis;
using System.Text;
using System.Threading.Tasks;

namespace LearnMe.HepMe
{
    public class MiscHelper
    {
        public static long GetTriangularNumber(long n)
        {
            // Formula: n * (n + 1) / 2
            return n * (n + 1) / 2;
        }

        public static void CreateTextToSpeechAudioClip(string text, string filepath)
        {
            using (var synth = new SpeechSynthesizer())
            {
                synth.SetOutputToWaveFile(filepath);
                synth.Speak(text);
                synth.SetOutputToDefaultAudioDevice();
            }
        }

        public static void SpeakText(string text, VoiceGender voiceGender = VoiceGender.Female)
        {
            using (var synth = new SpeechSynthesizer())
            {
                synth.SelectVoiceByHints(voiceGender);
                synth.Rate = -1;
                synth.Volume = 90;
                synth.Speak(text);
            }
        }
    }
}
