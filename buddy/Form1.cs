using Gma.System.MouseKeyHook;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Reflection.Emit;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace buddy
{

    public partial class Form1 : Form
    {
        private IKeyboardMouseEvents m_GlobalHook;
        private SoundPlayer typingAudio;
        private string frame1;
        private string frame2;
        private decimal idleTime;
        private decimal idleTimer;
        private decimal returnTimer;
        public Form1()
        {
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.TopMost = true;
            InitializeComponent();
            updateImage();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            m_GlobalHook = Hook.GlobalEvents();
            m_GlobalHook.KeyPress += GlobalHookKeyPress;
            KeyPreview = true;
            Console.WriteLine(KeyPreview);
            pictureBox1.ImageLocation = screenchan.Properties.Settings.Default.defaultImage;
        }



        private void GlobalHookKeyPress(object sender, KeyPressEventArgs e)
        {
            returnTimer = 0;
            idleTimer = 0;
            if (screenchan.Properties.Settings.Default.typingReactive)
            {
                if(pictureBox1.ImageLocation != frame1)
                {
                    
                    pictureBox1.ImageLocation = frame1;
                }
                else
                {

                    pictureBox1.ImageLocation = frame2;
                }
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (screenchan.Properties.Settings.Default.clickReactive)
            {
                returnTimer = 0;
                idleTimer = 0;
                pictureBox1.ImageLocation = screenchan.Properties.Settings.Default.clickFrame;
            }
            
            
        }

        public void updateImage()
        {
            if (screenchan.Properties.Settings.Default.defaultImage != null)
            {
                pictureBox1.ImageLocation = screenchan.Properties.Settings.Default.defaultImage;
            }
            else
            {
                Close();
            }
            if (screenchan.Properties.Settings.Default.frame1 != null)
            {
                frame1 = screenchan.Properties.Settings.Default.frame1;
            }
            else
            {
                frame1 = screenchan.Properties.Settings.Default.defaultImage;
            }
            if (screenchan.Properties.Settings.Default.frame2 != null)
            {
                frame2 = screenchan.Properties.Settings.Default.frame2;
            }
            else
            {
                frame2 = screenchan.Properties.Settings.Default.defaultImage;
            }
            if (screenchan.Properties.Settings.Default.idleReactive)
            {
                idleTime = screenchan.Properties.Settings.Default.idleWait;
                timer2.Enabled = true;
            }
            if (screenchan.Properties.Settings.Default.keyEnabled)
            {
                this.BackColor = screenchan.Properties.Settings.Default.keyColor;
                this.TransparencyKey = screenchan.Properties.Settings.Default.keyColor;
            }
            timer1.Enabled = screenchan.Properties.Settings.Default.followMouse;
            timer1.Interval = screenchan.Properties.Settings.Default.mouseDelay;
            Console.WriteLine(screenchan.Properties.Settings.Default.opacity / 100);
            this.Opacity = screenchan.Properties.Settings.Default.opacity/100;
            //typingAudio = new SoundPlayer(screenchan.Properties.Settings.Default.typingAudio);
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Location = new Point(MousePosition.X + 5, MousePosition.Y - 5);
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form2 settings = new Form2();
            settings.ShowDialog();
        }

        private void helpToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/tanookitail/type-pal");
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(screenchan.Properties.Settings.Default.buttonURL);
        }

        private void exitToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {

            idleTimer += 1;
            if(idleTimer/2 == idleTime && pictureBox1.ImageLocation != screenchan.Properties.Settings.Default.idleFrame)
            {
                pictureBox1.ImageLocation = screenchan.Properties.Settings.Default.idleFrame;
            }
        }

        private void idleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (screenchan.Properties.Settings.Default.idleReactive)
            {
                pictureBox1.ImageLocation = screenchan.Properties.Settings.Default.idleFrame;
                idleTimer = idleTime;
            }
            
        }

        private void defaultPosTimer_Tick(object sender, EventArgs e)
        {
            returnTimer += 1;
            if (returnTimer == 2)
            {
                pictureBox1.ImageLocation = screenchan.Properties.Settings.Default.defaultImage;
            }

            short keyStatus = GetAsyncKeyState(0x77);
            if ((keyStatus & 1) == 1)
            {
                timer1.Enabled = !timer1.Enabled;

            }
        }

        [DllImport("user32.dll")]
        static extern short GetAsyncKeyState(Int32 vKey);
    }



}
