using System;
using System.Windows.Forms;
using System.Speech.Synthesis;
using System.Speech.Recognition;
using System.Diagnostics;
using System.IO.Ports;

namespace Voice_Assistant
{
    public partial class Form1 : Form
    {
        SpeechSynthesizer speechSynthesizer = new SpeechSynthesizer();

        Choices commands = new Choices();
        SerialPort port = new SerialPort("COM3", 9600, Parity.None, 8, StopBits.One);

        bool wake = true;

        public Form1()
        {
            SpeechRecognitionEngine speechRecognitionEngine = new SpeechRecognitionEngine();
            commands.Add(new string[] { "restart", "update", "close", "wake", "sleep", "light on", "light off" });

            Grammar grammar = new Grammar(new GrammarBuilder(commands));

            try
            {
                speechRecognitionEngine.RequestRecognizerUpdate();
                speechRecognitionEngine.LoadGrammar(grammar);
                speechRecognitionEngine.SpeechRecognized += SpeechRecognitionEngine_SpeechRecognized;
                speechRecognitionEngine.SetInputToDefaultAudioDevice();
                speechRecognitionEngine.RecognizeAsync(RecognizeMode.Multiple);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

            speechSynthesizer.SelectVoiceByHints(VoiceGender.Male);
            InitializeComponent();
        }

        private void Say(string stuff)
        {
            speechSynthesizer.Speak(stuff);
            OutputTextBox.AppendText(stuff + Environment.NewLine);
        }
        private void Restart()
        {
            Process.Start(@"E:\My Works\programming\C#\my_programms\ARDUINO\Voice Assistant\bin\Debug\Voice Assistant.exe");
            Environment.Exit(0);
        }
        private static void KillProgramm(string processName)
        {
            Process[] procs = null;

            try
            {
                procs = Process.GetProcessesByName(processName);
                Process programm = procs[0];

                if (!programm.HasExited) programm.Kill();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            finally
            {
                if (procs != null)
                {
                    foreach (Process p in procs) p.Dispose();
                }
            }
        }

        private void SpeechRecognitionEngine_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string result = e.Result.Text;

            if (result == "wake")
            {
                wake = true;
                StateLabel.Text = "STATE: AWAKE";
                Say("I have been awaked");
            }
            if (result == "sleep")
            {
                wake = false;
                StateLabel.Text = "STATE: SLEEP MODE";
                Say("I'm in sleep mode");
            }

            if (wake)
            {
                if (result == "restart" || result == "update") Restart();
                if (result == "close") Environment.Exit(0);

                if (result == "light on")
                {
                    port.Open();
                    port.WriteLine("A");
                    Say("the lights is on");
                    port.Close();
                }
                if (result == "light off")
                {
                    port.Open();
                    port.WriteLine("B");
                    Say("the lights is off");
                    port.Close();
                }

                InputTextBox.AppendText(result + Environment.NewLine);
            }
        }
    }
}
