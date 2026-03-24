using System.ComponentModel;

namespace dictionary
{
    public partial class MainPage : ContentPage, INotifyPropertyChanged
    {
        bool isFavorite = false;
        public class BildFöremål 
        {
            public string Bild { get; set; } 
            public string Beskrivning { get; set; } 
            public int Nmr { get; set; }


        }
        public List<BildFöremål> Collection { get; set; } = new();

        public MainPage()
        {
            InitializeComponent();

            Collection = new List<BildFöremål>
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

            this.BindingContext = this;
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
        

        private void OnHeartClicked(object sender, EventArgs e) 
        {

            isFavorite = !isFavorite;

            if (isFavorite)
            {
                HeartButton.Source = "redheart.png";
            }
            else
            {
                HeartButton.Source = "heart.png";
            }
        }



    }

}
    
