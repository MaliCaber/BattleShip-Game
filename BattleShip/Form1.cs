using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace BattleShip
{
    public partial class Form1 : Form
    {
        public String[,] P1 = new String[10, 10];
        public String[,] CP = new String[10, 10];
        public Random R = new Random();
        public int x, y, brPogP1 = 0, brPogCP = 0, xCP, yCP;
        public int brCarP1 = 1, brCarCP = 1, brBatP1 = 2, brBatCP = 2, brDesP1 = 3, brDesCP = 3, brPatP1 = 3, brPatCP = 3;

        private void button1_Click(object sender, EventArgs e)
        {
            PrikazMatrice(CP);
        }

        public Form1()
        {
            InitializeComponent();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            this.Width = 930;
            this.Height = 600;
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    P1[i, j] = "~";
                    CP[i, j] = "~";
                }
            }


            PoljeIgrac();
            PoljeProtivnik();
            PrikazMatrice(CP);
            cpShipPlacer(CP);
            
                PrikazMatrice(CP);
            
        }

        public void PoljeIgrac()
        {
            int horizotal = 59;
            int vertical = 186;
            int j = 0, k = 0;
            Button[] buttonArray = new Button[100];

            for (int i = 0; i < buttonArray.Length; i++)
            {
                buttonArray[i] = new Button();
                buttonArray[i].Size = new Size(30, 30);
                buttonArray[i].Location = new Point(horizotal, vertical);
                if ((i == 9) || (i == 19) || (i == 29) || (i == 39) || (i == 49) ||
                 (i == 59) || (i == 69) || (i == 79) || (i == 89) || (i == 99))
                {
                    vertical = 186;
                    horizotal = horizotal + 36;
                }
                else
                    vertical = vertical + 36;
                this.Controls.Add(buttonArray[i]);
                if (j == 0)
                {
                    x = 0;
                }
                if ((k % 9) == 0)
                {
                    k = 0;
                    j++;
                    buttonArray[i].Tag = (j * 10) + k;
                }
                else
                {
                    buttonArray[i].Tag = (j * 10) + k;
                }
                buttonArray[i].Click += MatrixButtonClickP1;
            }
        }

        public void MatrixButtonClickP1(object sender, EventArgs e)
        {
            if (sender is Button)
            {
                Button b = sender as Button;
                if(Convert.ToInt32(b.Tag)==0)
                {
                    x = 0;
                    y = 0;
                }
                x = Convert.ToInt32(Math.Floor(Convert.ToDouble(b.Tag) / 10));
                y = Convert.ToInt32(b.Tag) % 10;
            }
            
        }

        public void PoljeProtivnik()
        {
            int horizotal = 515;
            int vertical = 186;
            Button[] buttonArray = new Button[100];
            int j=0, k=0;
            for (int i = 0; i < buttonArray.Length; i++)
            {
                buttonArray[i] = new Button();
                buttonArray[i].Size = new Size(30, 30);
                buttonArray[i].Location = new Point(horizotal, vertical);
                if ((i == 9) || (i == 19) || (i == 29) || (i == 39) || (i == 49) ||
                 (i == 59) || (i == 69) || (i == 79) || (i == 89) || (i == 99))
                {
                    vertical = 186;
                    horizotal = horizotal + 36;
                }
                else
                    vertical = vertical + 36;
                this.Controls.Add(buttonArray[i]);
                if(j==0)
                {
                    x = 0;
                }
                if((k%9)==0)
                {
                    k = 0;
                    j++;
                    buttonArray[i].Tag = j + k*10;
                }
                else
                {
                    buttonArray[i].Tag = j + k*10;
                }
                buttonArray[i].Click += MatrixButtonClick;
                k++;
            }
            
        }

        public void MatrixButtonClick(object sender, EventArgs e)
        {
            if (sender is Button)
            {
                Button b = sender as Button;
                if (Convert.ToInt32(b.Tag) == 0)
                {
                    x = 0;
                    y = 0;
                }
                else
                {
                    y = (Convert.ToInt32(Math.Floor(Convert.ToDouble(b.Tag) / 10)));
                    x = (Convert.ToInt32(b.Tag) % 10);
                }
                MessageBox.Show(Convert.ToString(b.Tag));
            }
            Control ctrl = ((Control)sender);
            int pomBrPog = brPogP1;
            int pomPat = brPatCP;
            p1Pucaj(CP, brPogP1);
            if (brPogP1 > pomBrPog)
            {
                ctrl.BackColor = Color.Green;
                pomBrPog = brPogP1;
            }
            else if (ctrl.BackColor != Color.Green)
            {
                ctrl.BackColor = Color.Red;
                pomBrPog = brPogP1;
            }
            if(pomPat>brPatCP)
            {
                ctrl.BackColor = Color.Yellow;
            }
            
        }

        public void cpShipPlacer(String[,] Matrica)
        {
            int carrier = 5;
            int battleship = 3;
            int destroyer = 2;
            int patrol = 1;
            int br=0;

            //Carrier
            int pomC = R.Next(10);
            if (pomC < 5)
            {
                //horizontalne
                int kol = R.Next(6);
                int red = R.Next(10);
                for (int i = 0; i < carrier; i++)
                {
                    Matrica[red,kol + i] = "C";
                }
            }
            else
            {
                //vertikalne
                int kol = R.Next(10);
                int red = R.Next(6);
                for (int i = 0; i < carrier; i++)
                {
                    Matrica[red + i,kol] = "C";
                }
            }

            br = 0;
            //BattleShip
            while (br < 2)
            {
                int pomB = R.Next(10);
                if (pomB < 5)
                {
                    //horizontalne
                    int kol = R.Next(8);
                    int red = R.Next(10);

                    for (int i = 0; i < battleship; i++)
                    {
                        while (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B")
                        {
                            kol = R.Next(8);
                            red = R.Next(10);
                        }
                    }
                    for (int i = 0; i < battleship; i++)
                    {
                        Matrica[red, kol + i] = "B";
                    }
                }
                else
                {
                    //vertikalne
                    int kol = R.Next(10);
                    int red = R.Next(8);
                    for (int i = 0; i < battleship; i++)
                    {
                        while (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B")
                        {
                            kol = R.Next(10);
                            red = R.Next(8);
                        }
                    }
                    for (int i = 0; i < battleship; i++)
                    {
                        Matrica[red + i, kol] = "B";
                    }
                }
                br++;
            }

            br = 0;
            //Destroyer
            while (br < 3)
            {
                int pomD = R.Next(10);
                if (pomD < 5)
                {
                    //horizontalne
                    int kol = R.Next(9);
                    int red = R.Next(10);

                    for (int i = 0; i < destroyer; i++)
                    {
                        while (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B" || Matrica[red, kol + i] == "D")
                        {
                            kol = R.Next(9);
                            red = R.Next(10);
                        }
                    }
                    for (int i = 0; i < destroyer; i++)
                    {
                        Matrica[red, kol + i] = "D";
                    }
                }
                else
                {
                    //vertikalne
                    int kol = R.Next(10);
                    int red = R.Next(9);
                    for (int i = 0; i < destroyer; i++)
                    {
                        while (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B" || Matrica[red + i, kol] == "D")
                        {
                            kol = R.Next(10);
                            red = R.Next(9);
                        }
                    }
                    for (int i = 0; i < destroyer; i++)
                    {
                        Matrica[red + i, kol] = "D";
                    }
                }
                br++;
            }

            br = 0;
            //PatrolBoat
            while (br < 3)
            {
                int pomP = R.Next(10);
                if (pomP < 5)
                {
                    //horizontalne
                    int kol = R.Next(10);
                    int red = R.Next(10);

                    for (int i = 0; i < patrol; i++)
                    {
                        while (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B" || Matrica[red, kol + i] == "D" || Matrica[red, kol + i] == "P")
                        {
                            kol = R.Next(10);
                            red = R.Next(10);
                        }
                    }
                    for (int i = 0; i < patrol; i++)
                    {
                        Matrica[red, kol + i] = "P";
                    }
                }
                else
                {
                    //vertikalne
                    int kol = R.Next(10);
                    int red = R.Next(10);
                    for (int i = 0; i < patrol; i++)
                    {
                        while (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B" || Matrica[red + i, kol] == "D" || Matrica[red + i, kol] == "P")
                        {
                            kol = R.Next(10);
                            red = R.Next(10);
                        }
                    }
                    for (int i = 0; i < patrol; i++)
                    {
                        Matrica[red + i, kol] = "P";
                    }
                }
                br++;
            }
            br = 0;
        }
        public void PrikazMatrice(String[,] Matrica)
        {
            lbPrikaz.Text = "";
            for (int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    lbPrikaz.Text = lbPrikaz.Text + (Matrica[i,j] + " ");
                }
                lbPrikaz.Text = lbPrikaz.Text + "\n";
            }

        }
        public void p1Pucaj(String[,] Matrica, int brPogodaka)
        {
            if (brPogodaka == 20)
            {
                MessageBox.Show("-----VI STE POBEDILI-----");
            }
            if (Matrica[x, y] == "C" || Matrica[x, y] == "B" || Matrica[x, y] == "D" || Matrica[x, y] == "P")
            {
                if (Matrica[x, y] == "X" || Matrica[x, y] == "M" || Matrica[x, y] == "!")
                {
                    MessageBox.Show("-----IZABERITE DRUGO POLJE-----");

                }
                else
                {
                    MessageBox.Show("-----POGODAK-----");
                    lbBrojPogodakaIgraca.Text = Convert.ToString(Convert.ToInt32(lbBrojPogodakaIgraca.Text) + 1);
                    brPogP1 = brPogP1 + 1;
                    if (Matrica[x, y] == "P")
                    {
                        MessageBox.Show("-----UNISTEN PATROLER-----");
                        brPatCP--;
                        Matrica[x, y] = "X";
                    }
                    else
                    {
                        Matrica[x, y] = "!";
                    }
                }
            }
            else
            { 
                if (Matrica[x, y] != "X" && Matrica[x, y] != "M" && Matrica[x, y] != "!" && Matrica[x, y] == "~")
                {
                    MessageBox.Show("-----OMASAJ-----");
                    Matrica[x, y] = "M";
                    cpPucaj(P1, brPogCP);
                }
                else
                {
                    MessageBox.Show("-----IZABERITE DRUGO POLJE-----");
                }
            }
        }
        public void cpPucaj(String[,] Matrica, int brPogodaka)
        {
            xCP = R.Next(10);
            yCP = R.Next(10);
            if(brPogodaka==20)
            {
                MessageBox.Show("-----COMP JE POBEDIO-----");
            }
            while(Matrica[xCP,yCP]=="X" || Matrica[xCP, yCP] == "M" || Matrica[xCP, yCP] == "!")
            {
                xCP = R.Next(10);
                yCP = R.Next(10);
            }
            
            if (Matrica[xCP, yCP] == "C" || Matrica[xCP, yCP] == "B" || Matrica[xCP, yCP] == "D" || Matrica[xCP, yCP] == "P")
            {
                MessageBox.Show("-----POGODAK COMP-----");
                lbBrojPogodakaRacunara.Text = Convert.ToString(Convert.ToInt32(lbBrojPogodakaRacunara.Text) + 1);
                brPogCP = brPogCP + 1;
                if (Matrica[xCP, yCP] == "P")
                {
                    MessageBox.Show("-----UNISTEN VAM JE PATROLER-----");
                    brPatCP--;
                    Matrica[xCP, yCP] = "X";
                    cpPucaj(P1, brPogCP);
                }
                else
                {
                    Matrica[xCP, yCP] = "!";
                    cpPucaj(P1, brPogCP);
                }
            }
            else
            {
                MessageBox.Show("-----OMASAJ COMP-----");
                Matrica[xCP, yCP] = "M";
            }
            
        }


        
    }
}
