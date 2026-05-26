using _3x3_Rubiks_cube.Properties;
using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3x3_Rubiks_cube
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            Color x1 = new Color();
            Color x2 = new Color();
            Color x3 = new Color();
            Color x4 = new Color();
            Color x6 = new Color();
            Color x7 = new Color();
            Color x8 = new Color();
            Color x9 = new Color();

            x1 = R1.BackColor;
            x2 = R2.BackColor;
            x3 = R3.BackColor;
            x4 = R4.BackColor;
            x6 = R6.BackColor;
            x7 = R7.BackColor;
            x8 = R8.BackColor;
            x9 = R9.BackColor;

            R1.BackColor = x7;
            R2.BackColor = x4;
            R3.BackColor = x1;
        
            R4.BackColor = x8;
            R6.BackColor = x2;

            R7.BackColor = x9;
            R8.BackColor = x6;
            R9.BackColor = x3;

            Color f9 = new Color();
            Color f6 = new Color();
            Color f3 = new Color();

            f9 = F9.BackColor;
            f6 = F6.BackColor;
            f3 = F3.BackColor;

            Color u9 = new Color();
            Color u6 = new Color();
            Color u3 = new Color();

            u9 = U9.BackColor;
            u6 = U6.BackColor;
            u3 = U3.BackColor;

            Color b1 = new Color();
            Color b4 = new Color();
            Color b7 = new Color();

            b1 = B1.BackColor;
            b4 = B4.BackColor;
            b7 = B7.BackColor;

            Color d9 = new Color();
            Color d6 = new Color();
            Color d3 = new Color();

            d9 = D9.BackColor;
            d6 = D6.BackColor;
            d3 = D3.BackColor;

            F3.BackColor = d3;
            F6.BackColor = d6;
            F9.BackColor = d9;

            U3.BackColor = f3;
            U6.BackColor = f6;
            U9.BackColor = f9;

            B1.BackColor = u9;
            B4.BackColor = u6;
            B7.BackColor = u3;

            D3.BackColor = b7;
            D6.BackColor = b4;
            D9.BackColor = b1;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn);
            simpleSound.Play();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Color x1 = new Color();
            Color x2 = new Color();
            Color x3 = new Color();
            Color x4 = new Color();
            Color x6 = new Color();
            Color x7 = new Color();
            Color x8 = new Color();
            Color x9 = new Color();

            x1 = R1.BackColor;
            x2 = R2.BackColor;
            x3 = R3.BackColor;
            x4 = R4.BackColor;
            x6 = R6.BackColor;
            x7 = R7.BackColor;
            x8 = R8.BackColor;
            x9 = R9.BackColor;

            R1.BackColor = x3;
            R2.BackColor = x6;
            R3.BackColor = x9;

            R4.BackColor = x2;
            R6.BackColor = x8;

            R7.BackColor = x1;
            R8.BackColor = x4;
            R9.BackColor = x7;


            Color f9 = new Color();
            Color f6 = new Color();
            Color f3 = new Color();

            f9 = F9.BackColor;
            f6 = F6.BackColor;
            f3 = F3.BackColor;

            Color u9 = new Color();
            Color u6 = new Color();
            Color u3 = new Color();

            u9 = U9.BackColor;
            u6 = U6.BackColor;
            u3 = U3.BackColor;

            Color b1 = new Color();
            Color b4 = new Color();
            Color b7 = new Color();

            b1 = B1.BackColor;
            b4 = B4.BackColor;
            b7 = B7.BackColor;

            Color d9 = new Color();
            Color d6 = new Color();
            Color d3 = new Color();

            d9 = D9.BackColor;
            d6 = D6.BackColor;
            d3 = D3.BackColor;

            F3.BackColor = u3;
            F6.BackColor = u6;
            F9.BackColor = u9;

            U3.BackColor = b7;
            U6.BackColor = b4;
            U9.BackColor = b1;

            B1.BackColor = d9;
            B4.BackColor = d6;
            B7.BackColor = d3;

            D3.BackColor = f3;
            D6.BackColor = f6;
            D9.BackColor = f9;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn5);
            simpleSound.Play();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Color f8 = new Color();
            Color f5 = new Color();
            Color f2 = new Color();

            f8 = F8.BackColor;
            f5 = F5.BackColor;
            f2 = F2.BackColor;

            Color u8 = new Color();
            Color u5 = new Color();
            Color u2 = new Color();

            u8 = U8.BackColor;
            u5 = U5.BackColor;
            u2 = U2.BackColor;

            Color b2 = new Color();
            Color b5 = new Color();
            Color b8 = new Color();

            b2 = B2.BackColor;
            b5 = B5.BackColor;
            b8 = B8.BackColor;

            Color d8 = new Color();
            Color d5 = new Color();
            Color d2 = new Color();

            d8 = D8.BackColor;
            d5 = D5.BackColor;
            d2 = D2.BackColor;

            F2.BackColor = u2;
            F5.BackColor = u5;
            F8.BackColor = u8;

            U2.BackColor = b8;
            U5.BackColor = b5;
            U8.BackColor = b2;

            B2.BackColor = d8;
            B5.BackColor = d5;
            B8.BackColor = d2;

            D2.BackColor = f2;
            D5.BackColor = f5;
            D8.BackColor = f8;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn7);
            simpleSound.Play();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Color f8 = new Color();
            Color f5 = new Color();
            Color f2 = new Color();

            f8 = F8.BackColor;
            f5 = F5.BackColor;
            f2 = F2.BackColor;

            Color u8 = new Color();
            Color u5 = new Color();
            Color u2 = new Color();

            u8 = U8.BackColor;
            u5 = U5.BackColor;
            u2 = U2.BackColor;

            Color b2 = new Color();
            Color b5 = new Color();
            Color b8 = new Color();

            b2 = B2.BackColor;
            b5 = B5.BackColor;
            b8 = B8.BackColor;

            Color d8 = new Color();
            Color d5 = new Color();
            Color d2 = new Color();

            d8 = D8.BackColor;
            d5 = D5.BackColor;
            d2 = D2.BackColor;

            F2.BackColor = d2;
            F5.BackColor = d5;
            F8.BackColor = d8;

            U2.BackColor = f2;
            U5.BackColor = f5;
            U8.BackColor = f8;

            B2.BackColor = u8;
            B5.BackColor = u5;
            B8.BackColor = u2;

            D2.BackColor = b8;
            D5.BackColor = b5;
            D8.BackColor = b2;
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn8);
            simpleSound.Play();
        }

        private void button5_Click(object sender, EventArgs e)
        {

            Color x1 = new Color();
            Color x2 = new Color();
            Color x3 = new Color();
            Color x4 = new Color();
            Color x6 = new Color();
            Color x7 = new Color();
            Color x8 = new Color();
            Color x9 = new Color();

            x1 = L1.BackColor;
            x2 = L2.BackColor;
            x3 = L3.BackColor;
            x4 = L4.BackColor;
            x6 = L6.BackColor;
            x7 = L7.BackColor;
            x8 = L8.BackColor;
            x9 = L9.BackColor;

            L1.BackColor = x7;
            L2.BackColor = x4;
            L3.BackColor = x1;
            L4.BackColor = x8;
            L6.BackColor = x2;
            L7.BackColor = x9;
            L8.BackColor = x6;
            L9.BackColor = x3;


            Color f7 = new Color();
            Color f4 = new Color();
            Color f1 = new Color();

            f7 = F7.BackColor;
            f4 = F4.BackColor;
            f1 = F1.BackColor;

            Color u7 = new Color();
            Color u4 = new Color();
            Color u1 = new Color();

            u7 = U7.BackColor;
            u4 = U4.BackColor;
            u1 = U1.BackColor;

            Color b3 = new Color();
            Color b6 = new Color();
            Color b9 = new Color();

            b3 = B3.BackColor;
            b6 = B6.BackColor;
            b9 = B9.BackColor;

            Color d7 = new Color();
            Color d4 = new Color();
            Color d1 = new Color();

            d7 = D7.BackColor;
            d4 = D4.BackColor;
            d1 = D1.BackColor;

            F1.BackColor = u1;
            F4.BackColor = u4;
            F7.BackColor = u7;

            U1.BackColor = b9;
            U4.BackColor = b6;
            U7.BackColor = b3;

            B3.BackColor = d7;
            B6.BackColor = d4;
            B9.BackColor = d1;

            D1.BackColor = f1;
            D4.BackColor = f4;
            D7.BackColor = f7;
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn5);
            simpleSound.Play();
        }

        private void button6_Click(object sender, EventArgs e)
        {

            Color x1 = new Color();
            Color x2 = new Color();
            Color x3 = new Color();
            Color x4 = new Color();
            Color x6 = new Color();
            Color x7 = new Color();
            Color x8 = new Color();
            Color x9 = new Color();

            x1 = L1.BackColor;
            x2 = L2.BackColor;
            x3 = L3.BackColor;
            x4 = L4.BackColor;
            x6 = L6.BackColor;
            x7 = L7.BackColor;
            x8 = L8.BackColor;
            x9 = L9.BackColor;

            L1.BackColor = x3;
            L2.BackColor = x6;
            L3.BackColor = x9;
            L4.BackColor = x2;
            L6.BackColor = x8;
            L7.BackColor = x1;
            L8.BackColor = x4;
            L9.BackColor = x7;


            Color f7 = new Color();
            Color f4 = new Color();
            Color f1 = new Color();

            f7 = F7.BackColor;
            f4 = F4.BackColor;
            f1 = F1.BackColor;

            Color u7 = new Color();
            Color u4 = new Color();
            Color u1 = new Color();

            u7 = U7.BackColor;
            u4 = U4.BackColor;
            u1 = U1.BackColor;

            Color b3 = new Color();
            Color b6 = new Color();
            Color b9 = new Color();

            b3 = B3.BackColor;
            b6 = B6.BackColor;
            b9 = B9.BackColor;

            Color d7 = new Color();
            Color d4 = new Color();
            Color d1 = new Color();

            d7 = D7.BackColor;
            d4 = D4.BackColor;
            d1 = D1.BackColor;

            F1.BackColor = d1;
            F4.BackColor = d4;
            F7.BackColor = d7;

            U1.BackColor = f1;
            U4.BackColor = f4;
            U7.BackColor = f7;

            B3.BackColor = u7;
            B6.BackColor = u4;
            B9.BackColor = u1;

            D1.BackColor = b9;
            D4.BackColor = b6;
            D7.BackColor = b3;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn8);
            simpleSound.Play();
        }

        private void button7_Click(object sender, EventArgs e)
        {
      

            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;
            Color f4 = F4.BackColor;
            Color f6 = F6.BackColor;
            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

            F1.BackColor = f7;
            F2.BackColor = f4;
            F3.BackColor = f1;

            F4.BackColor = f8;
            F6.BackColor = f2;

            F7.BackColor = f9;
            F8.BackColor = f6;
            F9.BackColor = f3;


          

            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;

           

            Color l9 = L9.BackColor;
            Color l6 = L6.BackColor;
            Color l3 = L3.BackColor;

          
            Color r1 = R1.BackColor;
            Color r4 = R4.BackColor;
            Color r7 = R7.BackColor;

            

            Color d1 = D1.BackColor;
            Color d2 = D2.BackColor;
            Color d3 = D3.BackColor;


            U7.BackColor = l9;
            U8.BackColor = l6;
            U9.BackColor = l3;

            R1.BackColor = u7;
            R4.BackColor = u8;
            R7.BackColor = u9;

            L9.BackColor = d3;
            L6.BackColor = d2;
            L3.BackColor = d1;

            D1.BackColor = r7;
            D2.BackColor = r4;
            D3.BackColor = r1;
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn7);
            simpleSound.Play();
        }

        private void button8_Click(object sender, EventArgs e)
        {
        
            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;
            Color f4 = F4.BackColor;
            Color f6 = F6.BackColor;
            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

            F1.BackColor = f3;
            F2.BackColor = f6;
            F3.BackColor = f9;

            F4.BackColor = f2;
            F6.BackColor = f8;

            F7.BackColor = f1;
            F8.BackColor = f4;
            F9.BackColor = f7;


           
            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;


            Color l9 = L9.BackColor;
            Color l6 = L6.BackColor;
            Color l3 = L3.BackColor;


            Color r1 = R1.BackColor;
            Color r4 = R4.BackColor;
            Color r7 = R7.BackColor;

            Color d1 = D1.BackColor;
            Color d2 = D2.BackColor;
            Color d3 = D3.BackColor;


            U7.BackColor = r1;
            U8.BackColor = r4;
            U9.BackColor = r7;

            R1.BackColor = d3;
            R4.BackColor = d2;
            R7.BackColor = d1;

            L9.BackColor = u7;
            L6.BackColor = u8;
            L3.BackColor = u9;

            D1.BackColor = l3;
            D2.BackColor = l6;
            D3.BackColor = l9;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn5);
            simpleSound.Play();
        }

        private void button9_Click(object sender, EventArgs e)
        {
         

            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;

          

            Color r1 = R1.BackColor;
            Color r2 = R2.BackColor;
            Color r3 = R3.BackColor;

         

            Color b1 = B1.BackColor;
            Color b2 = B2.BackColor;
            Color b3 = B3.BackColor;

          

            Color l1 = L1.BackColor;
            Color l2 = L2.BackColor;
            Color l3 = L3.BackColor;

            L1.BackColor = f1;
            L2.BackColor = f2;
            L3.BackColor = f3;

            F1.BackColor = r1;
            F2.BackColor = r2;
            F3.BackColor = r3;

            R1.BackColor = b1;
            R2.BackColor = b2;
            R3.BackColor = b3;

            B1.BackColor = l1;
            B2.BackColor = l2;
            B3.BackColor = l3;


        
            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;
            Color u4 = U4.BackColor;
            Color u6 = U6.BackColor;
            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;

            U1.BackColor = u7;
            U2.BackColor = u4;
            U3.BackColor = u1;
            U4.BackColor = u8;
            U6.BackColor = u2;
            U7.BackColor = u9;
            U8.BackColor = u6;
            U9.BackColor = u3;
            
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn7);
            simpleSound.Play();
        }

        private void button10_Click(object sender, EventArgs e)
        {
       
            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;

           

            Color r1 = R1.BackColor;
            Color r2 = R2.BackColor;
            Color r3 = R3.BackColor;

           

            Color b1 = B1.BackColor;
            Color b2 = B2.BackColor;
            Color b3 = B3.BackColor;

            Color l1 = L1.BackColor;
            Color l2 = L2.BackColor;
            Color l3 = L3.BackColor;

            L1.BackColor = b1;
            L2.BackColor = b2;
            L3.BackColor = b3;

            F1.BackColor = l1;
            F2.BackColor = l2;
            F3.BackColor = l3;

            R1.BackColor = f1;
            R2.BackColor = f2;
            R3.BackColor = f3;

            B1.BackColor = r1;
            B2.BackColor = r2;
            B3.BackColor = r3;


     
            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;
            Color u4 = U4.BackColor;
            Color u6 = U6.BackColor;
            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;

            U1.BackColor = u3;
            U2.BackColor = u6;
            U3.BackColor = u9;
            U4.BackColor = u2;
            U6.BackColor = u8;
            U7.BackColor = u1;
            U8.BackColor = u4;
            U9.BackColor = u7;
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn8);
            simpleSound.Play();
        }

        private void button12_Click(object sender, EventArgs e)
        {
           

            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

          
            Color r7 = R7.BackColor;
            Color r8 = R8.BackColor;
            Color r9 = R9.BackColor;


            Color b7 = B7.BackColor;
            Color b8 = B8.BackColor;
            Color b9 = B9.BackColor;

            

            Color l7 = L7.BackColor;
            Color l8 = L8.BackColor;
            Color l9 = L9.BackColor;

            F7.BackColor = l7;
            F8.BackColor = l8;
            F9.BackColor = l9;

            R7.BackColor = f7;
            R8.BackColor = f8;
            R9.BackColor = f9;

            B7.BackColor = r7;
            B8.BackColor = r8;
            B9.BackColor = r9; 

            L7.BackColor = b7;
            L8.BackColor = b8;
            L9.BackColor = b9;


            

            Color u1 = D1.BackColor;
            Color u2 = D2.BackColor;
            Color u3 = D3.BackColor;
            Color u4 = D4.BackColor;
            Color u6 = D6.BackColor;
            Color u7 = D7.BackColor;
            Color u8 = D8.BackColor;
            Color u9 = D9.BackColor;

            D1.BackColor = u7;
            D2.BackColor = u4;
            D3.BackColor = u1;
            D4.BackColor = u8;
            D6.BackColor = u2;
            D7.BackColor = u9;
            D8.BackColor = u6;
            D9.BackColor = u3;
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn6);
            simpleSound.Play();
        }

        private void button11_Click(object sender, EventArgs e)
        {


            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;


            Color r7 = R7.BackColor;
            Color r8 = R8.BackColor;
            Color r9 = R9.BackColor;

          
            Color b7 = B7.BackColor;
            Color b8 = B8.BackColor;
            Color b9 = B9.BackColor;

           

            Color l7 = L7.BackColor;
            Color l8 = L8.BackColor;
            Color l9 = L9.BackColor;

            F7.BackColor = r7;
            F8.BackColor = r8;
            F9.BackColor = r9;

            R7.BackColor = b7;
            R8.BackColor = b8;
            R9.BackColor = b9;

            B7.BackColor = l7;
            B8.BackColor = l8;
            B9.BackColor = l9;

            L7.BackColor = f7;
            L8.BackColor = f8;
            L9.BackColor = f9;


            Color u1 = D1.BackColor;
            Color u2 = D2.BackColor;
            Color u3 = D3.BackColor;
            Color u4 = D4.BackColor;
            Color u6 = D6.BackColor;
            Color u7 = D7.BackColor;
            Color u8 = D8.BackColor;
            Color u9 = D9.BackColor;

            D1.BackColor = u3;
            D2.BackColor = u6;
            D3.BackColor = u9;
            D4.BackColor = u2;
            D6.BackColor = u8;
            D7.BackColor = u1;
            D8.BackColor = u4;
            D9.BackColor = u7;
            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn5);
            simpleSound.Play();
        }

        private void button14_Click(object sender, EventArgs e)
        {


            Color x1 = B1.BackColor;
            Color x2 = B2.BackColor;
            Color x3 = B3.BackColor;
            Color x4 = B4.BackColor;
            Color x6 = B6.BackColor;
            Color x7 = B7.BackColor;
            Color x8 = B8.BackColor;
            Color x9 = B9.BackColor;

            B1.BackColor = x7;
            B2.BackColor = x4;
            B3.BackColor = x1;
            B4.BackColor = x8;
            B6.BackColor = x2;
            B7.BackColor = x9;
            B8.BackColor = x6;
            B9.BackColor = x3;

            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;           

            Color r3 = R3.BackColor;
            Color r6 = R6.BackColor;
            Color r9 = R9.BackColor;

            Color l1 = L1.BackColor;
            Color l4 = L4.BackColor;
            Color l7 = L7.BackColor;

            Color d7 = D7.BackColor;
            Color d8 = D8.BackColor;
            Color d9 = D9.BackColor;


            U1.BackColor = r3;
            U2.BackColor = r6;
            U3.BackColor = r9;

            R3.BackColor = d9;
            R6.BackColor = d8;
            R9.BackColor = d7;

            D7.BackColor = l1;
            D8.BackColor = l4;
            D9.BackColor = l7;

            L1.BackColor = u3;
            L4.BackColor = u2;
            L7.BackColor = u1;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn8);
            simpleSound.Play();
        }

        private void button13_Click(object sender, EventArgs e)
        {
            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;

            Color r3 = R3.BackColor;
            Color r6 = R6.BackColor;
            Color r9 = R9.BackColor;

            Color l1 = L1.BackColor;
            Color l4 = L4.BackColor;
            Color l7 = L7.BackColor;           

            Color d7 = D7.BackColor;
            Color d8 = D8.BackColor;
            Color d9 = D9.BackColor;


            U1.BackColor = l7;
            U2.BackColor = l4;
            U3.BackColor = l1;

            R3.BackColor = u1;
            R6.BackColor = u2;
            R9.BackColor = u3;

            D7.BackColor = r9;
            D8.BackColor = r6;
            D9.BackColor = r3;

            L1.BackColor = d7;
            L4.BackColor = d8;
            L7.BackColor = d9;           

            Color x1 = B1.BackColor;
            Color x2 = B2.BackColor;
            Color x3 = B3.BackColor;
            Color x4 = B4.BackColor;
            Color x6 = B6.BackColor;
            Color x7 = B7.BackColor;
            Color x8 = B8.BackColor;
            Color x9 = B9.BackColor;

            B1.BackColor = x3;
            B2.BackColor = x6;
            B3.BackColor = x9;
            B4.BackColor = x2;
            B6.BackColor = x8;
            B7.BackColor = x1;
            B8.BackColor = x4;
            B9.BackColor = x7;

            SoundPlayer simpleSound = new SoundPlayer(Resources.rubiksCubeTurn8);
            simpleSound.Play();
        }

        private void button15_Click(object sender, EventArgs e)
        {

            MessageBox.Show("Rubik’s Cube Notation Quick Guide\n\nR: Right face clockwise\n\nL: Left face clockwise\n\nU: Up (top) face clockwise\n\nD: Down (bottom) face clockwise\n\nF: Front face clockwise\n\nB: Back face clockwise");

        }

        private void button16_Click(object sender, EventArgs e)
        {
            Color r1 = R1.BackColor;
            Color r2 = R2.BackColor;
            Color r3 = R3.BackColor;
            Color r4 = R4.BackColor;
            Color r5 = R5.BackColor;
            Color r6 = R6.BackColor;
            Color r7 = R7.BackColor;
            Color r8 = R8.BackColor;
            Color r9 = R9.BackColor;

            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;
            Color f4 = F4.BackColor;
            Color f5 = F5.BackColor;
            Color f6 = F6.BackColor;
            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

            Color l1 = L1.BackColor;
            Color l2 = L2.BackColor;
            Color l3 = L3.BackColor;
            Color l4 = L4.BackColor;
            Color l5 = L5.BackColor;
            Color l6 = L6.BackColor;
            Color l7 = L7.BackColor;
            Color l8 = L8.BackColor;
            Color l9 = L9.BackColor;

            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;
            Color u4 = U4.BackColor;
            Color u6 = U6.BackColor;
            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;

            if (u1 == u2 && u2 == u3 && u3 == u4 && u4 == u6 && u6 == u7 && u7 == u8 && u8 == u9 &&
               r1 == r2 && r2 == r3 && r3 == r4 && r4 == r5 && r5 == r6 && r6 == r7 && r7 == r8 && r8 == r9 &&
               f1 == f2 && f2 == f3 && f3 == f4 && f4 == f5 && f5 == f6 && f6 == f7 && f7 == f8 && f8 == f9 &&
               l1 == l2 && l2 == l3 && l3 == l4 && l4 == l5 && l5 == l6 && l6 == l7 && l7 == l8 && l8 == l9
               )
            {
                MessageBox.Show("Scramble the cube before starting.");
            }
            else
            {
                label1.Text = minutes.ToString("00") + ":" + seconds.ToString("00");
                label1.ForeColor = Color.Green;
                timer1.Start();
            }
            

            

        }

        int seconds = 0;
        int minutes = 0;    

        private void timer1_Tick(object sender, EventArgs e)
        {
            seconds++;
            
            if (seconds >= 60)
            {
                minutes++;
                seconds= 0;
            }
            label1.Text = minutes.ToString("00") + ":" + seconds.ToString("00");

            Color r1 = R1.BackColor;
            Color r2 = R2.BackColor;
            Color r3 = R3.BackColor;
            Color r4 = R4.BackColor;
            Color r5 = R5.BackColor;
            Color r6 = R6.BackColor;
            Color r7 = R7.BackColor;
            Color r8 = R8.BackColor;
            Color r9 = R9.BackColor;

            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;
            Color f4 = F4.BackColor;
            Color f5 = F5.BackColor;
            Color f6 = F6.BackColor;
            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

            Color l1 = L1.BackColor;
            Color l2 = L2.BackColor;
            Color l3 = L3.BackColor;
            Color l4 = L4.BackColor;
            Color l5 = L5.BackColor;
            Color l6 = L6.BackColor;
            Color l7 = L7.BackColor;
            Color l8 = L8.BackColor;
            Color l9 = L9.BackColor;

            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;
            Color u4 = U4.BackColor;
            Color u6 = U6.BackColor;
            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;

            if(u1==u2 && u2==u3  && u3==u4 && u4==u6 && u6==u7 && u7==u8 && u8==u9 &&
               r1 == r2 && r2 == r3 && r3 == r4 && r4 == r5 && r5 == r6 && r6 == r7 && r7 == r8 && r8 == r9 &&
               f1 == f2 && f2 == f3 && f3 == f4 && f4 == f5 && f5 == f6 && f6 == f7 && f7 == f8 && f8 == f9 &&
               l1 == l2 && l2 == l3 && l3 == l4 && l4 == l5 && l5 == l6 && l6 == l7 && l7 == l8 && l8 == l9 
               )
            {
                timer1.Stop();

                seconds = 0;
                minutes = 0;
                pictureBox1.Visible = true;
                pictureBox2.Visible = true;
                SoundPlayer player = new SoundPlayer(Resources.tadaaa);
                player.Play();

                MessageBox.Show("Nice! you solved the cube in " + label1.Text);
                label1.Text = "00:00";
                pictureBox1.Visible = false;
                pictureBox2.Visible = false;
                label1.ForeColor = Color.Black;
            }


        }

        private void button17_Click(object sender, EventArgs e)
        {
            seconds = 0;
            minutes = 0;
            label1.Text = "00:00";
            label1.ForeColor = Color.Black;
            timer1.Stop();

            L1.BackColor = Color.Blue;
            L2.BackColor = Color.Blue;
            L3.BackColor = Color.Blue;
            L4.BackColor = Color.Blue;
            L5.BackColor = Color.Blue;
            L6.BackColor = Color.Blue;
            L7.BackColor = Color.Blue;
            L8.BackColor = Color.Blue;
            L9.BackColor = Color.Blue;

            F1.BackColor = Color.Red;
            F2.BackColor = Color.Red;
            F3.BackColor = Color.Red;
            F4.BackColor = Color.Red;
            F5.BackColor = Color.Red;
            F6.BackColor = Color.Red;
            F7.BackColor = Color.Red;
            F8.BackColor = Color.Red;
            F9.BackColor = Color.Red;

            R1.BackColor = Color.Green;
            R2.BackColor = Color.Green;
            R3.BackColor = Color.Green;
            R4.BackColor = Color.Green;
            R5.BackColor = Color.Green;
            R6.BackColor = Color.Green;
            R7.BackColor = Color.Green;
            R8.BackColor = Color.Green;
            R9.BackColor = Color.Green;

            U1.BackColor = Color.Yellow;
            U2.BackColor = Color.Yellow;
            U3.BackColor = Color.Yellow;
            U4.BackColor = Color.Yellow;
            U5.BackColor = Color.Yellow;
            U6.BackColor = Color.Yellow;
            U7.BackColor = Color.Yellow;
            U8.BackColor = Color.Yellow;
            U9.BackColor = Color.Yellow;

            B1.BackColor = Color.Orange;
            B2.BackColor = Color.Orange;
            B3.BackColor = Color.Orange;
            B4.BackColor = Color.Orange;
            B5.BackColor = Color.Orange;
            B6.BackColor = Color.Orange;
            B7.BackColor = Color.Orange;
            B8.BackColor = Color.Orange;
            B9.BackColor = Color.Orange;

            D1.BackColor = Color.White;
            D2.BackColor = Color.White;
            D3.BackColor = Color.White;
            D4.BackColor = Color.White;
            D5.BackColor = Color.White;
            D6.BackColor = Color.White;
            D7.BackColor = Color.White;
            D8.BackColor = Color.White;
            D9.BackColor = Color.White;

        }

        private void button19_Click(object sender, EventArgs e)
        {
            Color r1 = R1.BackColor;
            Color r2 = R2.BackColor;
            Color r3 = R3.BackColor;
            Color r4 = R4.BackColor;
            Color r5 = R5.BackColor;    
            Color r6 = R6.BackColor;
            Color r7 = R7.BackColor;
            Color r8 = R8.BackColor;
            Color r9 = R9.BackColor;

            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;
            Color f4 = F4.BackColor;
            Color f5 = F5.BackColor;
            Color f6 = F6.BackColor;
            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

            Color l1 = L1.BackColor;
            Color l2 = L2.BackColor;
            Color l3 = L3.BackColor;
            Color l4 = L4.BackColor;
            Color l5 = L5.BackColor;
            Color l6 = L6.BackColor;
            Color l7 = L7.BackColor;
            Color l8 = L8.BackColor;
            Color l9 = L9.BackColor;

            Color b1 = B1.BackColor;
            Color b2 = B2.BackColor;
            Color b3 = B3.BackColor;
            Color b4 = B4.BackColor;
            Color b5 = B5.BackColor;
            Color b6 = B6.BackColor;
            Color b7 = B7.BackColor;
            Color b8 = B8.BackColor;
            Color b9 = B9.BackColor;

            Color u1 = U1.BackColor;
            Color u2 = U2.BackColor;
            Color u3 = U3.BackColor;
            Color u4 = U4.BackColor;
            Color u5 = U5.BackColor;
            Color u6 = U6.BackColor;
            Color u7 = U7.BackColor;
            Color u8 = U8.BackColor;
            Color u9 = U9.BackColor;

            Color d1 = D1.BackColor;
            Color d2 = D2.BackColor;
            Color d3 = D3.BackColor;
            Color d4 = D4.BackColor;
            Color d5 = D5.BackColor;
            Color d6 = D6.BackColor;
            Color d7 = D7.BackColor;
            Color d8 = D8.BackColor;
            Color d9 = D9.BackColor;

            F1.BackColor = r1;
            F2.BackColor = r2;
            F3.BackColor = r3;
            F4.BackColor = r4;
            F5.BackColor = r5;
            F6.BackColor = r6;
            F7.BackColor = r7;
            F8.BackColor = r8;
            F9.BackColor = r9;

            R1.BackColor = b1;
            R2.BackColor = b2;
            R3.BackColor = b3;
            R4.BackColor = b4;
            R5.BackColor = b5;
            R6.BackColor = b6;
            R7.BackColor = b7;
            R8.BackColor = b8;
            R9.BackColor = b9;

            B1.BackColor = l1;
            B2.BackColor = l2;
            B3.BackColor = l3;
            B4.BackColor = l4;
            B5.BackColor = l5;
            B6.BackColor = l6;
            B7.BackColor = l7;
            B8.BackColor = l8;
            B9.BackColor = l9;

            L1.BackColor = f1;
            L2.BackColor = f2;
            L3.BackColor = f3;
            L4.BackColor = f4;
            L5.BackColor = f5;
            L6.BackColor = f6;
            L7.BackColor = f7;
            L8.BackColor = f8;
            L9.BackColor = f9;

            U1.BackColor = u7;
            U2.BackColor = u4;
            U3.BackColor = u1;
            U4.BackColor = u8;
            U6.BackColor = u2;
            U7.BackColor = u9;
            U8.BackColor = u6;
            U9.BackColor = u3;

            Color x1 = D1.BackColor;
            Color x2 = D2.BackColor;
            Color x3 = D3.BackColor;
            Color x4 = D4.BackColor;
            Color x6 = D6.BackColor;
            Color x7 = D7.BackColor;
            Color x8 = D8.BackColor;
            Color x9 = D9.BackColor;

            D1.BackColor = x3;
            D2.BackColor = x6;
            D3.BackColor = x9;
            D4.BackColor = x2;
            D6.BackColor = x8;
            D7.BackColor = x1;
            D8.BackColor = x4;
            D9.BackColor = x7;


            SoundPlayer sp = new SoundPlayer(Resources.turnY); 
            sp.Play();
        }

        private void button18_Click(object sender, EventArgs e)
        {
            Color x1 = D1.BackColor;
            Color x2 = D2.BackColor;
            Color x3 = D3.BackColor;
            Color x4 = D4.BackColor;
            Color x6 = D6.BackColor;
            Color x7 = D7.BackColor;
            Color x8 = D8.BackColor;
            Color x9 = D9.BackColor;

            D1.BackColor = x7;
            D2.BackColor = x4;
            D3.BackColor = x1;
            D4.BackColor = x8;
            D6.BackColor = x2;
            D7.BackColor = x9;
            D8.BackColor = x6;
            D9.BackColor = x3;

            Color y1 = U1.BackColor;
            Color y2 = U2.BackColor;
            Color y3 = U3.BackColor;
            Color y4 = U4.BackColor;
            Color y6 = U6.BackColor;
            Color y7 = U7.BackColor;
            Color y8 = U8.BackColor;
            Color y9 = U9.BackColor;

            U1.BackColor = y3;
            U2.BackColor = y6;
            U3.BackColor = y9;
            U4.BackColor = y2;
            U6.BackColor = y8;
            U7.BackColor = y1;
            U8.BackColor = y4;
            U9.BackColor = y7;

            Color r1 = R1.BackColor;
            Color r2 = R2.BackColor;
            Color r3 = R3.BackColor;
            Color r4 = R4.BackColor;
            Color r5 = R5.BackColor;
            Color r6 = R6.BackColor;
            Color r7 = R7.BackColor;
            Color r8 = R8.BackColor;
            Color r9 = R9.BackColor;

            Color f1 = F1.BackColor;
            Color f2 = F2.BackColor;
            Color f3 = F3.BackColor;
            Color f4 = F4.BackColor;
            Color f5 = F5.BackColor;
            Color f6 = F6.BackColor;
            Color f7 = F7.BackColor;
            Color f8 = F8.BackColor;
            Color f9 = F9.BackColor;

            Color l1 = L1.BackColor;
            Color l2 = L2.BackColor;
            Color l3 = L3.BackColor;
            Color l4 = L4.BackColor;
            Color l5 = L5.BackColor;
            Color l6 = L6.BackColor;
            Color l7 = L7.BackColor;
            Color l8 = L8.BackColor;
            Color l9 = L9.BackColor;

            Color b1 = B1.BackColor;
            Color b2 = B2.BackColor;
            Color b3 = B3.BackColor;
            Color b4 = B4.BackColor;
            Color b5 = B5.BackColor;
            Color b6 = B6.BackColor;
            Color b7 = B7.BackColor;
            Color b8 = B8.BackColor;
            Color b9 = B9.BackColor;

            R1.BackColor = f1;
            R2.BackColor = f2;
            R3.BackColor = f3;
            R4.BackColor = f4;
            R5.BackColor = f5;
            R6.BackColor = f6;
            R7.BackColor = f7;
            R8.BackColor = f8;
            R9.BackColor = f9;

            F1.BackColor = l1;
            F2.BackColor = l2;
            F3.BackColor = l3;
            F4.BackColor = l4;
            F5.BackColor = l5;
            F6.BackColor = l6;
            F7.BackColor = l7;
            F8.BackColor = l8;
            F9.BackColor = l9;

            L1.BackColor = b1;
            L2.BackColor = b2;
            L3.BackColor = b3;
            L4.BackColor = b4;
            L5.BackColor = b5;
            L6.BackColor = b6;
            L7.BackColor = b7;
            L8.BackColor = b8;
            L9.BackColor = b9;

            B1.BackColor = r1;
            B2.BackColor = r2;
            B3.BackColor = r3;
            B4.BackColor = r4;
            B5.BackColor = r5;
            B6.BackColor = r6;
            B7.BackColor = r7;
            B8.BackColor = r8;
            B9.BackColor = r9;

            SoundPlayer sp = new SoundPlayer(Resources.turnYp);
            sp.Play();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        private void button21_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int x = rnd.Next(20, 100);

            List<Button> btnClick = new List<Button>();

            btnClick.Add(button1);
            btnClick.Add(button2);
            btnClick.Add(button3);
            btnClick.Add(button4);
            btnClick.Add(button5);
            btnClick.Add(button6);
            btnClick.Add(button7);
            btnClick.Add(button8);
            btnClick.Add(button9);
            btnClick.Add(button10);
            btnClick.Add(button11);
            btnClick.Add(button12);

            for (int i = 0; i < x; i++)
            {
                int rndIntex = rnd.Next(0, 12);

                btnClick[rndIntex].PerformClick();

            }
        }
    }
}
