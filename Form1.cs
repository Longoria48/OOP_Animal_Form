namespace AnimalApp
{
    public partial class Form1 : Form
    {

        List<Animal> animals = new List<Animal>();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string animalSpecies = "";
            string animalName = "";
            string animalSound = "";

            Animal myNewAnimal;
            //Animal myNewAnimal = new Animal();

            //Did the user fill in all 3 values?
            if (!String.IsNullOrEmpty(txtAnimalSpecies.Text) &&
               !String.IsNullOrEmpty(txtAnimalName.Text) &&
               !String.IsNullOrEmpty(txtAnimalSound.Text))
            {
                //update the variables with their textbox values
                animalSpecies = txtAnimalSpecies.Text;
                animalName = txtAnimalName.Text;
                animalSound = txtAnimalSound.Text;

                myNewAnimal = new Animal(animalSpecies, animalName, animalSound);
            }
            else if (!String.IsNullOrEmpty(txtAnimalSpecies.Text) &&
                    !String.IsNullOrEmpty(txtAnimalName.Text))
            {
                //update the variables with their textbox values
                animalSpecies = txtAnimalSpecies.Text;
                animalName = txtAnimalName.Text;

                myNewAnimal = new Animal(animalSpecies, animalName);
            }
            else if (!String.IsNullOrEmpty(txtAnimalSpecies.Text))
            {
                //update the variables with their textbox values
                animalSpecies = txtAnimalSpecies.Text;
                myNewAnimal = new Animal(animalSpecies);
            }
            else
            {
                myNewAnimal = new Animal();
            }

            animals.Add(myNewAnimal);
            OutputLabel.Text = "Animal added.";
            //listAnimals.Items.Add(myNewAnimal);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OutputLabel.Text = "";
            foreach(Animal currAnimal in animals)
            {
                listAnimals.Items.Add("Species: " + currAnimal.Species + 
                                      "| Name: " + currAnimal.Name + 
                                      "| Noise: " + currAnimal.makeNoise());
            }
        }
    }
}
