namespace AnimalApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtAnimalSpecies = new TextBox();
            txtAnimalName = new TextBox();
            txtAnimalSound = new TextBox();
            button1 = new Button();
            listAnimals = new ListBox();
            OutputLabel = new Label();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(292, 9);
            label1.Name = "label1";
            label1.Size = new Size(189, 32);
            label1.TabIndex = 0;
            label1.Text = "Animal Catalog";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(21, 70);
            label2.Name = "label2";
            label2.Size = new Size(115, 21);
            label2.TabIndex = 1;
            label2.Text = "Animal Species";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(26, 120);
            label3.Name = "label3";
            label3.Size = new Size(105, 21);
            label3.TabIndex = 2;
            label3.Text = "Animal Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(26, 164);
            label4.Name = "label4";
            label4.Size = new Size(108, 21);
            label4.TabIndex = 3;
            label4.Text = "Animal Sound";
            // 
            // txtAnimalSpecies
            // 
            txtAnimalSpecies.Location = new Point(177, 68);
            txtAnimalSpecies.Name = "txtAnimalSpecies";
            txtAnimalSpecies.Size = new Size(162, 23);
            txtAnimalSpecies.TabIndex = 4;
            // 
            // txtAnimalName
            // 
            txtAnimalName.Location = new Point(177, 118);
            txtAnimalName.Name = "txtAnimalName";
            txtAnimalName.Size = new Size(162, 23);
            txtAnimalName.TabIndex = 5;
            // 
            // txtAnimalSound
            // 
            txtAnimalSound.Location = new Point(177, 166);
            txtAnimalSound.Name = "txtAnimalSound";
            txtAnimalSound.Size = new Size(162, 23);
            txtAnimalSound.TabIndex = 6;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(32, 226);
            button1.Name = "button1";
            button1.Size = new Size(99, 39);
            button1.TabIndex = 7;
            button1.Text = "Add Animal";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // listAnimals
            // 
            listAnimals.FormattingEnabled = true;
            listAnimals.ItemHeight = 15;
            listAnimals.Location = new Point(394, 69);
            listAnimals.Name = "listAnimals";
            listAnimals.Size = new Size(349, 304);
            listAnimals.TabIndex = 8;
            // 
            // OutputLabel
            // 
            OutputLabel.AutoSize = true;
            OutputLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            OutputLabel.Location = new Point(34, 312);
            OutputLabel.Name = "OutputLabel";
            OutputLabel.Size = new Size(72, 21);
            OutputLabel.TabIndex = 9;
            OutputLabel.Text = "Output: ";
            // 
            // button2
            // 
            button2.Location = new Point(177, 226);
            button2.Name = "button2";
            button2.Size = new Size(97, 39);
            button2.TabIndex = 10;
            button2.Text = "Show Animals";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button2);
            Controls.Add(OutputLabel);
            Controls.Add(listAnimals);
            Controls.Add(button1);
            Controls.Add(txtAnimalSound);
            Controls.Add(txtAnimalName);
            Controls.Add(txtAnimalSpecies);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtAnimalSpecies;
        private TextBox txtAnimalName;
        private TextBox txtAnimalSound;
        private Button button1;
        private ListBox listAnimals;
        private Label OutputLabel;
        private Button button2;
    }
}
