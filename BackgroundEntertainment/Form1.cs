using System.Diagnostics;

namespace BackgroundEntertainment
{
    struct Profile
    {
        public Profile(string name, string goldenMoment, string cocktail, int starsEarned, string secretIngredient)
        {
            Name = name;
            GoldenMoment = goldenMoment;
            Cocktail = cocktail;
            TotalStarsEarned = starsEarned; 
            SecretIngredient = secretIngredient;
        }

        public string Name = "";
        public string GoldenMoment = "";
        public string Cocktail = "";
        public int TotalStarsEarned = 0;
        public string SecretIngredient = "";
    }


    public partial class Form1 : Form
    {
        static DateTime previousTime;
        private bool fadedIn = false;

        List<Profile> list = new List<Profile>();

        public Form1()
        {
            InitializeComponent();

            previousTime = DateTime.Now;
            fadedIn = false;

            panel1.Parent = BackgroundSnow;
            panel1.BackColor = Color.Transparent;
            panel1.Visible = true;
            BackgroundSnow.SendToBack();

            InitializeProfiles();
            SetProfile();
        }

        private void InitializeProfiles()
        {
            list.Add(new Profile("Boudewijn", "Dat ik mijn studie heb afgerond", "Black Devil Martini", -1, "Shots"));
            list.Add(new Profile("DENNIS", "Een eigen huis, een plek onder de zon", "Scroppino", 1, "Peper en zout"));
            list.Add(new Profile("Loes Bakker", "Mijn trouwdag", "Pornstar martini", 2, "Genoeg alcohol"));
            list.Add(new Profile("Fabio", "De start", "Long Island ice tea", 1, "Gezelligheid"));

            list.Add(new Profile("Gijs", "Caspers poep eiland incident", "Hertog jan", 1, "Mosterd"));
            list.Add(new Profile("Charlotte de Haan", "Toen ik mijn vriend ontmoette", "Aperol spritz", 1, "Gezelligheid"));
            list.Add(new Profile("Buck", "Golden shower van tjeerd en fabio", "Degene met het hoogste percentage alcohol", 1, "Kwakje"));
            list.Add(new Profile("Luka", "Vuur", "Molotovcoctail", 1, "Alcohol"));
            list.Add(new Profile("Guido Hogeveen", "Vinea", "Long Island ice tea", 1, "M"));
            list.Add(new Profile("Sabrina", "Die moet ik nog opgraven", "Volgens chat gpt een Mojito of pina voldaan\n (niet te zuilen overigens 🤣)", 1, "Gezelligheid en plezier"));

            list.Add(new Profile("Baas-Jan", "Aankomst in Spanje na zes dagen rijden ", "Black Manhattan", 1, "Gezelligheid"));
            list.Add(new Profile("Carlo", "Weet ik niet", "Piña Colada", 1, "Stront"));
            list.Add(new Profile("Julian", "Mn 1e maandsalaris", "Van 4 mannen", 1, "Veel vlees"));
            list.Add(new Profile("Tjeerd", "Appartement krijgen", "Dark n stormy", 1, "Cocaine"));
            list.Add(new Profile("Mack", "Hessel die in de bus gaat ", "Long Island ice tea", 1, "67 mango’s"));
            list.Add(new Profile("Anne Floor", "Loes haar bruiloft ", "Tequila Sunrise", 1, "Gezelligheid"));

            list.Add(new Profile("Pieter", "M’n 21 diner", "Sex on the beach", 1, "Eten"));
            list.Add(new Profile("Ela Brantsma", "Rijbewijs halennn", "Dark n stormy", 1, "De beste outfit aanhebben"));
            list.Add(new Profile("Lisa", "Bruiloft van Loes", "g+t", 1, "alc."));
            list.Add(new Profile("Mike", "Huis gekocht", "Tarwe gerst smoothie", 1, "Volwaardige liefde"));
            list.Add(new Profile("Rutger", "Hamburger gegeten op 03-07-2025", "Manhattan", 1, "Alcohol"));
            list.Add(new Profile("Hessel", "Ja", "Long Island ice tea", 1, "Cocaine"));

            list = list.OrderBy(x => Guid.NewGuid()).ToList();
        }

        int lastProfileIndex = 0;

        private void SetProfile()
        {
            profileNameText.Text = list[lastProfileIndex].Name;
            goldMomentText.Text = list[lastProfileIndex].GoldenMoment;
            starCountText.Text = "Verdient " + list[lastProfileIndex].TotalStarsEarned + " sterren!";
            cocktailText.Text = list[lastProfileIndex].Cocktail;
            ingredientText.Text = list[lastProfileIndex].SecretIngredient;
            
            if(Path.Exists(Application.StartupPath + "\\Pics\\" + list[lastProfileIndex].Name + ".png"))
            {
                profilePic.Load(Application.StartupPath + "\\Pics\\" + list[lastProfileIndex].Name + ".png");
            }          

            if (lastProfileIndex == list.Count - 1)
            {
                lastProfileIndex = 0;
                return;
            }

            lastProfileIndex++;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Screen screen = Screen.FromControl(this);

            int x = screen.WorkingArea.Right - this.Width - 100;
            int y = screen.WorkingArea.Bottom - this.Height - 100;

            this.Location = new Point(x, y);
        }

        private void FadeTimer_Tick(object sender, EventArgs e)
        {
            if (this.Opacity >= 1 && !fadedIn)
            {
                fadedIn = true;

                if (!ShowMenuTimer.Enabled)
                {
                    ShowMenuTimer.Enabled = true;
                }

                ShowMenuTimer.Start();
                FadeTimer.Stop();
                return;
            }
            else if (this.Opacity <= 0 && fadedIn)
            {
                SetProfile();
                fadedIn = false;
            }

            if (!fadedIn)
            {
                this.Opacity += 2 * GetDeltaTime();
            }
            else if (fadedIn)
            {
                this.Opacity -= 2 * GetDeltaTime();
            }
        }

        static double GetDeltaTime()
        {
            DateTime currentTime = DateTime.Now;
            TimeSpan deltaTime = currentTime - previousTime;
            previousTime = currentTime;

            return deltaTime.TotalSeconds;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color borderColor = Color.FromArgb(255, 255, 87, 47);
            int borderTickness = 5;

            using (Pen borderPen = new Pen(borderColor, borderTickness))
            {
                Rectangle borderRect = new Rectangle(
                    x: borderTickness / 2,
                    y: borderTickness / 2,
                    width: this.ClientSize.Width - borderTickness,
                    height: this.ClientSize.Height - borderTickness
                );

                e.Graphics.DrawRectangle(borderPen, borderRect);
            }
        }


        double showScreenTimer = 0;
        private void ShowMenuTimer_Tick(object sender, EventArgs e)
        {
            showScreenTimer += 1 * GetDeltaTime();

            if (showScreenTimer > 5)
            {
                FadeTimer.Start();

                showScreenTimer = 0;
                ShowMenuTimer.Stop();
                return;
            }
        }
    }
}
