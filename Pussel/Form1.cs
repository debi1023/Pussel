using System.Diagnostics.Metrics;
using System.Xml.Schema;

namespace Pussel
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int counter1 = 1;
        int counter2 = 1;
        int counter3 = 1;
        int counter4 = 1;
        int counter5 = 1;
        int counter6 = 1;
        int counter7 = 1;
        int counter8 = 1;
        int counter9 = 1;

        

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            counter1 = counter1 + 1;

            if (counter1 == 1)
            {
                pictureBox1.Image = pictureBox1.Image = Properties.Resources.row_1_column_1;
            }
            if (counter1 == 2)
            {
                pictureBox1.Image = pictureBox1.Image = Properties.Resources.cat_row_1_column_1;
            }

            if (counter1 == 3)
            {
                pictureBox1.Image = pictureBox1.Image = Properties.Resources.ocean_row_1_column_1;
            }
            if (counter1 == 4)
            {
                pictureBox1.Image = pictureBox1.Image = Properties.Resources.space_row_1_column_1;
            }
            if (counter1 > 4)
            {
                counter1 = 0;
            }
            pattern();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            counter2 = counter2 + 1;


            if (counter2 == 1)
            {
                pictureBox2.Image = pictureBox2.Image = Properties.Resources.row_1_column_2;
            }
            if (counter2 == 2)
            {
                pictureBox2.Image = pictureBox2.Image = Properties.Resources.cat_row_1_column_2;
            }

            if (counter2 == 3)
            {
                pictureBox2.Image = pictureBox2.Image = Properties.Resources.ocean_row_1_column_2;
            }
            if (counter2 == 4)
            {
                pictureBox2.Image = pictureBox2.Image = Properties.Resources.space_row_1_column_2;
            }
            if (counter2 > 4)
            {
                counter2 = 0;
            }
            pattern();


        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            counter3 = counter3 + 1;


            if (counter3 == 1)
            {
                pictureBox3.Image = pictureBox3.Image = Properties.Resources.row_1_column_3;
            }
            if (counter3 == 2)
            {
                pictureBox3.Image = pictureBox3.Image = Properties.Resources.cat_row_1_column_3;
            }

            if (counter3 == 3)
            {
                pictureBox3.Image = pictureBox3.Image = Properties.Resources.ocean_row_1_column_3;
            }
            if (counter3 == 4)
            {
                pictureBox3.Image = pictureBox3.Image = Properties.Resources.space_row_1_column_3;
            }
            if (counter3 > 4)
            {
                counter3 = 0;
            }
            pattern();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            counter4 = counter4 + 1;


            if (counter4 == 1)
            {
                pictureBox4.Image = pictureBox4.Image = Properties.Resources.row_2_column_1;
            }
            if (counter4 == 2)
            {
                pictureBox4.Image = pictureBox4.Image = Properties.Resources.cat_row_2_column_1;
            }

            if (counter4 == 3)
            {
                pictureBox4.Image = pictureBox4.Image = Properties.Resources.ocean_row_2_column_1;
            }
            if (counter4 == 4)
            {
                pictureBox4.Image = pictureBox4.Image = Properties.Resources.space_row_2_column_1;
            }
            if (counter4 > 4)
            {
                counter4 = 0;
            }
            pattern();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            counter5 = counter5 + 1;


            if (counter5 == 1)
            {
                pictureBox5.Image = pictureBox5.Image = Properties.Resources.row_2_column_2;
            }
            if (counter5 == 2)
            {
                pictureBox5.Image = pictureBox5.Image = Properties.Resources.cat_row_2_column_2;
            }

            if (counter5 == 3)
            {
                pictureBox5.Image = pictureBox5.Image = Properties.Resources.ocean_row_2_column_2;
            }
            if (counter5 == 4)
            {
                pictureBox5.Image = pictureBox5.Image = Properties.Resources.space_row_2_column_2;
            }
            if (counter5 > 4)
            {
                counter5 = 0;
            }
            pattern();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            counter6 = counter6 + 1;


            if (counter6 == 1)
            {
                pictureBox6.Image = pictureBox6.Image = Properties.Resources.row_2_column_3;
            }
            if (counter6 == 2)
            {
                pictureBox6.Image = pictureBox6.Image = Properties.Resources.cat_row_2_column_3;
            }

            if (counter6 == 3)
            {
                pictureBox6.Image = pictureBox6.Image = Properties.Resources.ocean_row_2_column_3;
            }
            if (counter6 == 4)
            {
                pictureBox6.Image = pictureBox6.Image = Properties.Resources.space_row_2_column_3;
            }
            if (counter6 > 4)
            {
                counter6 = 0;
            }
            pattern();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            counter7 = counter7 + 1;


            if (counter7 == 1)
            {
                pictureBox7.Image = pictureBox7.Image = Properties.Resources.row_3_column_1;
            }
            if (counter7 == 2)
            {
                pictureBox7.Image = pictureBox7.Image = Properties.Resources.cat_row_3_column_1;
            }

            if (counter7 == 3)
            {
                pictureBox7.Image = pictureBox7.Image = Properties.Resources.ocean_row_3_column_1;
            }
            if (counter7 == 4)
            {
                pictureBox7.Image = pictureBox7.Image = Properties.Resources.space_row_3_column_1;
            }
            if (counter7 > 4)
            {
                counter7 = 0;
            }
            pattern();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            counter8 = counter8 + 1;

            if (counter8 == 1)
            {
                pictureBox8.Image = pictureBox8.Image = Properties.Resources.row_3_column_2;
            }
            if (counter8 == 2)
            {
                pictureBox8.Image = pictureBox8.Image = Properties.Resources.cat_row_3_column_2;
            }

            if (counter8 == 3)
            {
                pictureBox8.Image = pictureBox8.Image = Properties.Resources.ocean_row_3_column_2;
            }
            if (counter8 == 4)
            {
                pictureBox8.Image = pictureBox8.Image = Properties.Resources.space_row_3_column_2;
            }
            if (counter8 > 4)
            {
                counter8 = 0;
            }


            pattern();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            counter9 = counter9 + 1;

            if (counter9 == 1)
            {
                pictureBox9.Image = pictureBox9.Image = Properties.Resources.row_3_column_3;
            }
            if (counter9 == 2)
            {
                pictureBox9.Image = pictureBox9.Image = Properties.Resources.cat_row_3_column_3;
            }

            if (counter9 == 3)
            {
                pictureBox9.Image = pictureBox9.Image = Properties.Resources.ocean_row_3_column_3;
            }
            if (counter9 == 4)
            {
                pictureBox9.Image = pictureBox9.Image = Properties.Resources.space_row_3_column_3;
            }
            if (counter9 > 4)
            {
                counter9 = 0;
            }

            pattern();
        }
        private void pattern()
        {

        

            if (counter1 == counter2 && 
                counter1 == counter3 && 
                counter1 == counter4 &&
                counter1 == counter5 && 
                counter1 == counter6 && 
                counter1 == counter7 &&
                counter1 == counter8 && 
                counter1 == counter9)
            {
                if (counter1 == 1)
                {
                    MessageBox.Show("You solved the puzzle! The pattern is: Standard");
                }
                else if (counter1 == 2)
                {
                    MessageBox.Show("You solved the puzzle! The pattern is: Cat");
                }
                else if (counter1 == 3)
                {
                    MessageBox.Show("You solved the puzzle! The pattern is: Ocean");
                }
                else if (counter1 == 4)
                {
                    MessageBox.Show("You solved the puzzle! The pattern is: Space");
                }
                            
            
            }
        }
        

        
    }
}

