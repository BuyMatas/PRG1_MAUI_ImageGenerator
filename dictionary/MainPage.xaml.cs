using System.ComponentModel;

namespace dictionary
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        public class BildFöremål //en sak jag har skapat. Den heter foto och det är vad den kan innehålla.
        {
            public string Bild { get; set; } //en av innehållen
            public string Beskrivning { get; set; } //det andra innehållet.
            public int Nmr { get; set; } //sifrran för alla innehålle (används för random)
        }
        public List<BildFöremål> Collection { get; set; } = new();//Jag skapade en lista av foton (foto album) och vad foton ska innehålla samt hämta den informationen utan att någon kan ändra på den.

        public MainPage()
        {
            InitializeComponent();

            Collection = new List<BildFöremål> //lägger i vad som ska finnas i listan.
            {
                new BildFöremål { Bild = "beach.jpg", Beskrivning = "En bild av en otrolig strand i spanien", Nmr = 0},
                new BildFöremål { Bild = "lbs.jpg", Beskrivning = "Detta är Lbs kreative gymnasiet", Nmr = 1},
                new BildFöremål { Bild = "exitdoor.jpg", Beskrivning = "Nödutgångs", Nmr = 2},
                new BildFöremål { Bild = "kidipad.jpg", Beskrivning = "Ett barn som sitter och spelar spel på sin ipad", Nmr = 3},
                new BildFöremål { Bild = "kiwi.jpg", Beskrivning = "En otrolig gulig fågel från australien", Nmr = 4},
                new BildFöremål { Bild = "papper.jpg", Beskrivning = "papper", Nmr = 5},
                new BildFöremål { Bild = "stol.jpg", Beskrivning = "stol", Nmr = 6},
                new BildFöremål { Bild = "table.jpg", Beskrivning = "bord", Nmr = 7},
                new BildFöremål { Bild = "ai.jpg", Beskrivning = "Hur ai kommer se ut när de får en fysisk kropp", Nmr = 8},
                new BildFöremål { Bild = "manai.jpg", Beskrivning = "Är conversationer med Ai positiva? Kort svar: ja!", Nmr = 9},
            };

            this.BindingContext = this; //Detta är vart ifrån gränssnittet ska få sin information. Tänkt på det som en bro mellan UI och Codebehind (vart UI ska få sin data ifrån).
        }

        private BildFöremål _valdBild;
        public BildFöremål ValdBild
        {
            get => _valdBild;
            set
            {
                _valdBild = value;
                OnPropertyChanged();
            }
        }
        private void OnSlumpaBildClicked(object sender, EventArgs e)
        {
            Random random = new Random();
            int index = random.Next(Collection.Count);

            
            ValdBild = Collection[index];
        }



    }

}
    
