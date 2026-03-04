using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormKeyPress_Kem.H
{
  public partial class Form1 : Form
  {
        int yatay=100;
        int dikey = 200; 
     public Form1()
     {
         InitializeComponent();
     }

     private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            
            char key = e.KeyChar;
            
             lb1.Text = $"basılan tuş {key}  yatay {yatay} dikey {dikey}";
         
     }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode==Keys.Left)
            {
                yatay += 50;  

                
            }
            else if (e.KeyCode == Keys.Right)
            {
                yatay-= 50;

            }
            else if (e.KeyCode==Keys.Up)
            {
                dikey += 50;
            }
            else if (e.KeyCode==Keys.Down)
            {
                dikey -= 50;
            }
        }

     

        private void Form1_Shown(object sender, EventArgs e)
        {
            
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
