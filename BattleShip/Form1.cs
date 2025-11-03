using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading;
namespace BattleShip
{
    public partial class Form1 : Form
    {
        
        public String[,] P1 = new String[10, 10];
        public String[,] CP = new String[10, 10];
        public Button[] buttonArray = new Button[100];
        public Random R = new Random();
        public int x, y, brPogP1 = 0, brPogCP = 0, xCP, yCP;
        public int brCarP1 = 5, brCarCP = 5, brPatP1 = 3, brPatCP = 3;
        public int brBatP10 = 3, brBatP11 = 3, brBatCP0 = 3, brBatCP1 = 3;
        public int brDesP10 = 2, brDesP11 = 2, brDesP12 = 2, brDesCP0 = 2, brDesCP1 = 2, brDesCP2 = 2;
        public int PosCar = 1, PosBat = 2, PosDes = 3, PosPat = 3;

        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }



        private void BtnNewGame_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        public string username;
        public Form1(string user)
        {
            
            InitializeComponent();
            username = user;
            this.FormClosed += Form1_FormClosed;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            groupBox1.Text = username;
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
            cbSelect.SelectedIndex = 0;

            PoljeIgrac();
            PoljeProtivnik();
            //PrikazMatrice(CP, P1);
            cpShipPlacer(CP);
            //PrikazMatrice(CP, P1);

            AzurirajBrojBrodova();

        }
        public void PoljeIgrac()
        {
            int horizotal = 59;
            int vertical = 186;
            int j = 0, k = 0;
            //Button[] buttonArray = new Button[100];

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
                if ((k % 9) == 1)
                {
                    k = 0;
                    j++;
                    buttonArray[i].Tag = j + k * 10;
                }
                else
                {
                    buttonArray[i].Tag = j + k * 10;
                }
                buttonArray[i].Click += MatrixButtonClickP1;
                k++;
            }
        }
        public void MatrixButtonClickP1(object sender, EventArgs e)
        {
            Button b = sender as Button;
            if (sender is Button)
            {
                if (Convert.ToInt32(b.Tag) == 0)
                {
                    x = 0;
                    y = 0;
                }
                x = Convert.ToInt32(Math.Floor(Convert.ToDouble(b.Tag) / 10));
                y = Convert.ToInt32(b.Tag) % 10;
            }
            MessageBox.Show(x + "," + y);

            //Postavljanje brodova
            Button b1 = b;
            if (cbSelect.SelectedIndex == 0)
            {
                if (PosCar == 0)
                {
                    MessageBox.Show("-----IZABERITE DRUGI BROD-----");
                }
                else
                {
                    CarPos(P1);

                }
            }
            if (cbSelect.SelectedIndex == 1)
            {
                if (PosBat == 0)
                {
                    MessageBox.Show("-----IZABERITE DRUGI BROD-----");
                }
                else
                {
                    BatPos(P1);
                }
            }
            if (cbSelect.SelectedIndex == 2)
            {
                if (PosDes == 0)
                {
                    MessageBox.Show("-----IZABERITE DRUGI BROD-----");
                }
                else
                {
                    DestPos(P1);
                }
            }
            if (cbSelect.SelectedIndex == 3)
            {
                if (PosPat == 0)
                {
                    MessageBox.Show("-----IZABERITE DRUGI BROD-----");
                }
                else
                {
                    PatPos(P1);
                }
            }

        }

        

        public void PoljeProtivnik()
        {
            int horizotal = 515;
            int vertical = 186;
            Button[] buttonArrayCP = new Button[100];
            int j=0, k=0;
            for (int i = 0; i < buttonArray.Length; i++)
            {
                buttonArrayCP[i] = new Button();
                buttonArrayCP[i].Size = new Size(30, 30);
                buttonArrayCP[i].Location = new Point(horizotal, vertical);
                if ((i == 9) || (i == 19) || (i == 29) || (i == 39) || (i == 49) ||
                 (i == 59) || (i == 69) || (i == 79) || (i == 89) || (i == 99))
                {
                    vertical = 186;
                    horizotal = horizotal + 36;
                }
                else
                    vertical = vertical + 36;
                this.Controls.Add(buttonArrayCP[i]);
                if(j==0)
                {
                    x = 0;
                }
                if((k%9)==1)
                {
                    k = 0;
                    j++;
                    buttonArrayCP[i].Tag = j + k*10;
                }
                else
                {
                    buttonArrayCP[i].Tag = j + k*10;
                }
                buttonArrayCP[i].Click += MatrixButtonClick;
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
            if (PosCar == 0 && PosBat == 0 && PosDes == 0 && PosPat == 0)
            {
                p1Pucaj(CP, brPogP1);
                if (brPogP1 > pomBrPog)
                {
                    ctrl.BackColor = Color.Green;
                    pomBrPog = brPogP1;
                }
                else if (ctrl.BackColor != Color.Green)
                {
                    if (ctrl.BackColor == Color.Yellow)
                    {
                        ctrl.BackColor = Color.Yellow;
                    }
                    else
                    {
                        ctrl.BackColor = Color.Red;
                        pomBrPog = brPogP1;
                    }
                }
               
            }
            else
            {
                MessageBox.Show("-NISU SVI BRODOVI POSTAVLJENI-");
            }
        }
        public void cpShipPlacer(String[,] Matrica)
        {
            int carrier = 5;
            int battleship = 3;
            int destroyer = 2;
            int patrol = 1;
            int br = 0;

            //Carrier
            int pomC = R.Next(10);
            if (pomC < 5)
            {
                //horizontalne
                int kol = R.Next(6);
                int red = R.Next(10);
                for (int i = 0; i < carrier; i++)
                {
                    Matrica[red, kol + i] = "C";
                }
            }
            else
            {
                //vertikalne
                int kol = R.Next(10);
                int red = R.Next(6);
                for (int i = 0; i < carrier; i++)
                {
                    Matrica[red + i, kol] = "C";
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
                ponovo:
                    for (int i = 0; i < battleship; i++)
                    {
                        while (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B0" || Matrica[red, kol + i] == "B1")
                        {
                            kol = R.Next(8);
                            red = R.Next(10);
                            goto ponovo;
                        }
                    }
                    for (int i = 0; i < battleship; i++)
                    {
                        Matrica[red, kol + i] = "B" + br;
                    }
                }
                else
                {
                    //vertikalne
                    int kol = R.Next(10);
                    int red = R.Next(8);
                ponovo:
                    for (int i = 0; i < battleship; i++)
                    {
                        while (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B0" || Matrica[red + i, kol] == "B1")
                        {
                            kol = R.Next(10);
                            red = R.Next(8);
                            goto ponovo;
                        }
                    }
                    for (int i = 0; i < battleship; i++)
                    {
                        Matrica[red + i, kol] = "B" + br;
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
                ponovo:
                    for (int i = 0; i < destroyer; i++)
                    {
                        while (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B0" || Matrica[red, kol + i] == "B1" || Matrica[red, kol + i] == "D0" || Matrica[red, kol + i] == "D1" || Matrica[red, kol + i] == "D2")
                        {
                            kol = R.Next(9);
                            red = R.Next(10);
                            goto ponovo;
                        }
                    }
                    for (int i = 0; i < destroyer; i++)
                    {
                        Matrica[red, kol + i] = "D" + br;
                    }
                }
                else
                {
                    //vertikalne
                    int kol = R.Next(10);
                    int red = R.Next(9);
                ponovo:
                    for (int i = 0; i < destroyer; i++)
                    {
                        while (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B0" || Matrica[red + i, kol] == "B1" || Matrica[red + i, kol] == "D0" || Matrica[red + i, kol] == "D1" || Matrica[red + i, kol] == "D2")
                        {
                            kol = R.Next(10);
                            red = R.Next(9);
                            goto ponovo;
                        }
                    }
                    for (int i = 0; i < destroyer; i++)
                    {
                        Matrica[red + i, kol] = "D" + br;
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
                ponovo:
                    for (int i = 0; i < patrol; i++)
                    {
                        while (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B0" || Matrica[red, kol + i] == "B1" || Matrica[red, kol + i] == "D0" || Matrica[red, kol + i] == "D1" || Matrica[red, kol + i] == "D2" || Matrica[red, kol + i] == "P0" || Matrica[red, kol + i] == "P1" || Matrica[red, kol + i] == "P2")
                        {
                            kol = R.Next(10);
                            red = R.Next(10);
                            goto ponovo;
                        }
                    }
                    for (int i = 0; i < patrol; i++)
                    {
                        Matrica[red, kol + i] = "P" + br;
                    }
                }
                else
                {
                    //vertikalne
                    int kol = R.Next(10);
                    int red = R.Next(10);
                ponovo:
                    for (int i = 0; i < patrol; i++)
                    {
                        while (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B0" || Matrica[red + i, kol] == "B1" || Matrica[red + i, kol] == "D0" || Matrica[red + i, kol] == "D1" || Matrica[red + i, kol] == "D2" || Matrica[red + i, kol] == "P0" || Matrica[red + i, kol] == "P1" || Matrica[red + i, kol] == "P2")
                        {
                            kol = R.Next(10);
                            red = R.Next(10);
                            goto ponovo;
                        }
                    }
                    for (int i = 0; i < patrol; i++)
                    {
                        Matrica[red + i, kol] = "P" + br;
                    }
                }
                br++;
            }
            br = 0;
        }

        public void p1Pucaj(String[,] Matrica, int brPogodaka)
        {
            
            if (Matrica[x, y] == "C" || Matrica[x, y] == "B0" || Matrica[x, y] == "B1" || Matrica[x, y] == "D0" || Matrica[x, y] == "D1" || Matrica[x, y] == "D2" || Matrica[x, y] == "P0" || Matrica[x, y] == "P1" || Matrica[x, y] == "P2")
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
                    if (Matrica[x, y] == "P0" || Matrica[x, y] == "P1" || Matrica[x, y] == "P2")
                    {
                        MessageBox.Show("-----UNISTEN PATROLER-----");
                        brPatCP--;
                        Matrica[x, y] = "X";
                        AzurirajBrojBrodova();
                    }
                    else if (Matrica[x,y] =="C")
                    {
                        brCarCP--;
                        Matrica[x, y] = "X";
                        if (brCarCP==0)
                        {
                            MessageBox.Show("-----UNISTEN CARRIER-----");
                            AzurirajBrojBrodova();
                        }
                    }
                    else if (Matrica[x, y] == "B0")
                    {
                        brBatCP0--;
                        Matrica[x, y] = "X";
                        if (brBatCP0 == 0)
                        {
                            MessageBox.Show("-----UNISTEN BATTLESHIP-----");
                            AzurirajBrojBrodova();
                        }
                    }
                    else if (Matrica[x, y] == "B1")
                    {
                        brBatCP1--;
                        Matrica[x, y] = "X";
                        if (brBatCP1 == 0)
                        {
                            MessageBox.Show("-----UNISTEN BATTLESHIP-----");
                            AzurirajBrojBrodova();
                        }
                    }
                    else if (Matrica[x, y] == "D0")
                    {
                        brDesCP0--;
                        Matrica[x, y] = "X";
                        if (brDesCP0 == 0)
                        {
                            MessageBox.Show("-----UNISTEN DESTROYER-----");
                            AzurirajBrojBrodova();
                        }
                    }
                    else if (Matrica[x, y] == "D1")
                    {
                        brDesCP1--;
                        Matrica[x, y] = "X";
                        if (brDesCP1 == 0)
                        {
                            MessageBox.Show("-----UNISTEN DESTROYER-----");
                            AzurirajBrojBrodova();
                        }
                    }
                    else if (Matrica[x, y] == "D2")
                    {
                        brDesCP2--;
                        Matrica[x, y] = "X";
                        if (brDesCP2 == 0)
                        {
                            MessageBox.Show("-----UNISTEN DESTROYER-----");
                            AzurirajBrojBrodova();
                        }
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
            if (brPogP1 == 20)
            {
                MessageBox.Show("-----VI STE POBEDILI-----");
            }
        }

        //ovde nesto uradi da pa pokusaj

       /* public void SkenBrodova(String[,] Matrica)
        {
            for(int i=0;i<10;i++)
            {
                for(int j=0;j<10;j++)
                {
                    while(Matrica[i,j]!="D0")
                    {

                    }
                }
            }
        }
        */

        public void cpPucaj(String[,] Matrica, int brPogodaka)
        {
            xCP = R.Next(10);
            yCP = R.Next(10);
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
                buttonArray[xCP + yCP*10].BackColor = Color.Green;
                if (Matrica[xCP, yCP] == "P0" || Matrica[xCP, yCP] == "P1" || Matrica[xCP, yCP] == "P2")
                {
                    MessageBox.Show("-----UNISTEN VAM JE PATROLER-----");
                    brPatP1--;
                    Matrica[xCP, yCP] = "X";
                    AzurirajBrojBrodova();
                    cpPucaj(P1, brPogCP);
                }
                else if (Matrica[xCP, yCP] == "C")
                {
                    brCarP1--;
                    Matrica[xCP, yCP] = "X";
                    if (brCarP1 == 0)
                    {
                        MessageBox.Show("-----UNISTEN VAM JE CARRIER-----");
                        AzurirajBrojBrodova();
                    }
                    cpPucaj(P1, brPogCP);
                }
                else if (Matrica[xCP, yCP] == "B0")
                {
                    brBatP10--;
                    Matrica[xCP, yCP] = "X";
                    if (brBatP10 == 0)
                    {
                        MessageBox.Show("-----UNISTEN VAM JE BATTLESHIP-----");
                        AzurirajBrojBrodova();
                    }
                    cpPucaj(P1, brPogCP);
                }
                else if (Matrica[xCP, yCP] == "B1")
                {
                    brBatP11--;
                    Matrica[xCP, yCP] = "X";
                    if (brBatP11 == 0)
                    {
                        MessageBox.Show("-----UNISTEN VAM JE BATTLESHIP-----");
                        AzurirajBrojBrodova();
                    }
                    cpPucaj(P1, brPogCP);
                }
                else if (Matrica[xCP, yCP] == "D0")
                {
                    brDesP10--;
                    Matrica[xCP, yCP] = "X";
                    if (brDesP10 == 0)
                    {
                        MessageBox.Show("-----UNISTEN VAM JE DESTROYER-----");
                        AzurirajBrojBrodova();
                    }
                    cpPucaj(P1, brPogCP);
                }
                else if (Matrica[xCP, yCP] == "D1")
                {
                    brDesP11--;
                    Matrica[xCP, yCP] = "X";
                    if (brDesP11 == 0)
                    {
                        MessageBox.Show("-----UNISTEN VAM JE DESTROYER-----");
                        AzurirajBrojBrodova();
                    }
                    cpPucaj(P1, brPogCP);
                }
                else if (Matrica[xCP, yCP] == "D2")
                {
                    brDesP12--;
                    Matrica[xCP, yCP] = "X";
                    if (brDesP12 == 0)
                    {
                        MessageBox.Show("-----UNISTEN VAM JE DESTROYER-----");
                        AzurirajBrojBrodova();
                    }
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
                buttonArray[xCP + yCP*10].BackColor = Color.Red;
            }
            if (brPogCP == 20)
            {
                MessageBox.Show("-----COMP JE POBEDIO-----");
            }
        }
        public void CarPos(String[,] Matrica)
        {
            if (rbHoriz.Checked)
            {
                if (x <= 5)
                {
                    int kol = x;
                    int red = y;

                    for (int i = 0; i < 5; i++)
                    {
                        Matrica[red, kol + i] = "C";
                        buttonArray[red + (kol+i)*10].BackColor=Color.Blue;
                    }
                    PosCar = PosCar - 1;
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }
            if (rbVert.Checked)
            {
                if (y <= 5)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 5; i++)
                    {
                        Matrica[red + i, kol] = "C";
                        buttonArray[(red+i) + kol*10].BackColor=Color.Blue;
                    }
                    PosCar = PosCar - 1;
                }

                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }
        }
        public void BatPos(String[,] Matrica)
        {
            bool pom = false;
            if (rbHoriz.Checked)
            {
                if (x <= 7)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 3; i++)
                    {
                        if (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B") 
                        {
                            MessageBox.Show("-IZABERITE DRUGO POLJE-\n-PREKLAPAJU SE BRODOVI-");
                            pom = true;
                        }
                    }
                    if (pom == false)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            Matrica[red, kol + k] = "B";
                            buttonArray[red + (kol + k) * 10].BackColor = Color.Yellow;
                        }
                        PosBat = PosBat - 1;
                    }
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }
            if (rbVert.Checked)
            {
                bool pom1 = false;
                if (y <= 7)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 3; i++)
                    {
                        if (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B") 
                        {
                            MessageBox.Show("-IZABERITE DRUGO POLJE-\n-PREKLAPAJU SE BRODOVI-");
                            pom1 = true;
                        }
                    }
                    if (pom1 == false)
                    {
                        for (int k = 0; k < 3; k++)
                        {
                            Matrica[red + k, kol] = "B";
                            buttonArray[(red + k) + kol * 10].BackColor = Color.Yellow;
                        }
                        PosBat = PosBat - 1;
                    }
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }



        }
        public void DestPos(String[,] Matrica)
        {
            bool pom = false;
            if (rbHoriz.Checked)
            {
                if (x <= 8)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 2; i++)
                    {
                        if (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B" || Matrica[red, kol + i] == "D")
                        {
                            MessageBox.Show("-IZABERITE DRUGO POLJE-\n-PREKLAPAJU SE BRODOVI-");
                            pom = true;
                        }
                    }
                    if (pom == false)
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            Matrica[red, kol + k] = "D";
                            buttonArray[red + (kol + k) * 10].BackColor = Color.HotPink;
                        }
                        PosDes = PosDes - 1;
                    }
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }
            if (rbVert.Checked)
            {
                bool pom1 = false;
                if (y <= 8)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 2; i++)
                    {
                        if (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B" || Matrica[red + i, kol] == "D")
                        {
                            MessageBox.Show("-IZABERITE DRUGO POLJE-\n-PREKLAPAJU SE BRODOVI-");
                            pom1 = true;
                        }
                    }
                    if (pom1 == false)
                    {
                        for (int k = 0; k < 2; k++)
                        {
                            Matrica[red + k, kol] = "D";
                            buttonArray[(red + k) + kol * 10].BackColor = Color.HotPink;
                        }
                        PosDes = PosDes - 1;
                    }
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }

        }
        public void PatPos(String[,] Matrica)
        {
            bool pom = false;
            if (rbHoriz.Checked)
            {
                if (x <= 9)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 1; i++)
                    {
                        if (Matrica[red, kol + i] == "C" || Matrica[red, kol + i] == "B" || Matrica[red, kol + i] == "D" || Matrica[red, kol + i] == "P")
                        {
                            MessageBox.Show("-IZABERITE DRUGO POLJE-\n-PREKLAPAJU SE BRODOVI-");
                            pom = true;
                        }
                    }
                    if (pom == false)
                    {
                        for (int k = 0; k < 1; k++)
                        {
                            Matrica[red, kol + k] = "P";
                            buttonArray[red + (kol + k) * 10].BackColor = Color.Black;
                        }
                        PosPat = PosPat - 1;
                    }
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }
            if (rbVert.Checked)
            {
                bool pom1 = false;
                if (y <= 9)
                {
                    int kol = x;
                    int red = y;
                    for (int i = 0; i < 1; i++)
                    {
                        if (Matrica[red + i, kol] == "C" || Matrica[red + i, kol] == "B" || Matrica[red + i, kol] == "D" || Matrica[red + i, kol] == "P")
                        {
                            MessageBox.Show("-IZABERITE DRUGO POLJE-\n-PREKLAPAJU SE BRODOVI-");
                            pom1 = true;
                        }
                    }
                    if (pom1 == false)
                    {
                        for (int k = 0; k < 1; k++)
                        {
                            Matrica[red + k, kol] = "P";
                            buttonArray[(red + k) + kol * 10].BackColor = Color.Black;
                        }
                        PosPat = PosPat - 1;
                    }
                }
                else
                {
                    MessageBox.Show("-IZABERITE DRUGO POLJE- \n -PREVISE JE BLIZU IVICE-");
                }
            }
        }

        public void AzurirajBrojBrodova()
        {
            int brCarriersP1 = (brCarP1 > 0) ? 1 : 0;
            int brBattleshipsP1 = ((brBatP10 > 0) ? 1 : 0) + ((brBatP11 > 0) ? 1 : 0);
            int brDestroyersP1 = ((brDesP10 > 0) ? 1 : 0) + ((brDesP11 > 0) ? 1 : 0) + ((brDesP12 > 0) ? 1 : 0);
            int brPatrolsP1 = brPatP1;

            int brCarriersCP = (brCarCP > 0) ? 1 : 0;
            int brBattleshipsCP = ((brBatCP0 > 0) ? 1 : 0) + ((brBatCP1 > 0) ? 1 : 0);
            int brDestroyersCP = ((brDesCP0 > 0) ? 1 : 0) + ((brDesCP1 > 0) ? 1 : 0) + ((brDesCP2 > 0) ? 1 : 0);
            int brPatrolsCP = brPatCP;

            label43.Text = "Carrier: " + brCarriersP1;
            label45.Text = "Battleship: " + brBattleshipsP1;
            label46.Text = "Destroyer: " + brDestroyersP1;
            label47.Text = "Patroler: " + brPatrolsP1;

            label50.Text = "Carrier: " + brCarriersCP;
            label49.Text = "Battleship: " + brBattleshipsCP;
            label48.Text = "Destroyer: " + brDestroyersCP;
            label44.Text = "Patroler: " + brPatrolsCP;
        }
        
        
    }
}