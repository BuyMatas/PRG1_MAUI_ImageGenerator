namespace dictionary
{
    public partial class MainPage : ContentPage
    {
        public class BildFöremål //en sak jag har skapat. Den heter foto och det är vad den kan innehålla.
        {
            public string Bild { get; set; }  //en av innehållen
            public string Beskrivning { get; set; } //det andra innehållet.
            public int Nmr { get; set; } //sifrran för alla innehålle (används för random)
        }
        public List<BildFöremål> Bilder { get; set; } //Jag skapade en lista av foton (foto album) och vad foton ska innehålla samt hämta den informationen utan att någon kan ändra på den.

        public MainPage()
        {
            InitializeComponent();

            Bilder = new List<BildFöremål> //lägger i vad som ska finnas i listan.
            {
                new BildFöremål { Bild = "beach.jpg", Beskrivning = "En bild av en otrolig strand i spanien", Nmr = 1},
                new BildFöremål { Bild = "lbs.jpg", Beskrivning = "Detta är Lbs kreative gymnasiet", Nmr = 2},
                new BildFöremål { Bild = "exitdoor.jpg", Beskrivning = "Nödutgångs", Nmr = 3},
                new BildFöremål { Bild = "HOLY backpic.jpg", Beskrivning = "En otrolig bild på ett berg under natt himeln", Nmr = 4},
                new BildFöremål { Bild = "KIWI BIRD -W-.jpg", Beskrivning = "En otrolig gulig fågel från australien", Nmr = 5},
                new BildFöremål { Bild = "papper.jpg", Beskrivning = "papper", Nmr = 6},
                new BildFöremål { Bild = "stol.jpg", Beskrivning = "stol", Nmr = 7},
                new BildFöremål { Bild = "table.jpg", Beskrivning = "bord", Nmr = 8},
                new BildFöremål { Bild = "Träd-slide2.jpg", Beskrivning = "Upp sågade träd", Nmr = 9},
                new BildFöremål { Bild = "Träsli4.jpg", Beskrivning = "En bild på fina trä brädor", Nmr = 10},
            };

            this.BindingContext = this; //Detta är vart ifrån gränssnittet ska få sin information. Tänkt på det som en bro mellan UI och Codebehind (vart UI ska få sin data ifrån).
        }

        int randomNumr;
        public int BildButton(Object sender, EventArgs e)
        {
            Random random = new Random(); //skapar en random nummer
            int randomNumr = random.Next(11); // Random nummer cap på 10 (1-10) 
            return randomNumr;
        }

        private void Bild(object sender)
        {
            BildFöremål Valdbild = null;

            foreach(var bild in Bilder)
            {
                if (bild.Nmr == randomNumr)
                {
                    Valdbild = bild; //Bilden är val efter att den matchade den random nummret med dens klassade nummer.
                    break; //stoppar loopen
                }
            }

            BindingContext = this; 
        }



    }

}
    
