namespace dictionary
{
    public partial class MainPage : ContentPage
    {
        public class BildFöremål //en sak jag har skapat. Den heter foto och det är vad den kan innehålla.
        {
            public string Bild { get; set; }  //en av innehållen
            public string Beskrivning { get; set; } //det andra innehållet.
        }
        public List<BildFöremål> Bilder { get; set; } //Jag skapade en lista av foton (foto album) och vad foton ska innehålla samt hämta den informationen utan att någon kan ändra på den.

        public MainPage()
        {
            InitializeComponent();

            Bilder = new List<BildFöremål> //lägger i vad som ska finnas i listan.
            {
                new BildFöremål { Bild = "beach.jpg", Beskrivning = "En bild av en otrolig strand i spanien" },
                new BildFöremål { Bild = "lbs.jpg", Beskrivning = "Detta är Lbs kreative gymnasiet"},
                new BildFöremål { Bild = "exitdoor.jpg", Beskrivning = "Nödutgångs"},
                new BildFöremål { Bild = "HOLY backpic.jpg", Beskrivning = "En otrolig bild på ett berg under natt himeln"},
                new BildFöremål { Bild = "KIWI BIRD -W-.jpg", Beskrivning = "En otrolig gulig fågel från australien"},
                new BildFöremål { Bild = "papper.jpg", Beskrivning = "papper"},
                new BildFöremål { Bild = "stol.jpg", Beskrivning = "stol"},
                new BildFöremål { Bild = "table.jpg", Beskrivning = "bord"},
                new BildFöremål { Bild = "Träd-slide2.jpg", Beskrivning = "Upp sågade träd"},

            };

            this.BindingContext = this; //Detta är vart ifrån gränssnittet ska få sin information. Tänkt på det som en bro mellan UI och Codebehind (vart UI ska få sin data ifrån).
        }



    }

}
    
