using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace buddy
{
    public partial class Form2 : Form
    {
        private string defaultImagePre;
        private string frame1Pre;
        private string frame2Pre;
        private string clickImagePre;
        private string idleImagePre;
        private Form1 mainForm;


        public Form2()
        {
            InitializeComponent();
            defaultPreview.ImageLocation = screenchan.Properties.Settings.Default.defaultImage;
            frame1Preview.ImageLocation = screenchan.Properties.Settings.Default.frame1;
            frame2Preview.ImageLocation = screenchan.Properties.Settings.Default.frame2;
            typingCheckbox.Checked = screenchan.Properties.Settings.Default.typingReactive;
            idleCheckbox.Checked = screenchan.Properties.Settings.Default.idleReactive;
            idleFramePreview.ImageLocation = screenchan.Properties.Settings.Default.idleFrame;
            numericUpDown1.Value = screenchan.Properties.Settings.Default.idleWait;
            textBox2.Text = screenchan.Properties.Settings.Default.buttonURL;
            colorDialog1.Color = screenchan.Properties.Settings.Default.keyColor;
            button1.BackColor = colorDialog1.Color;
            keyCheck.Checked = screenchan.Properties.Settings.Default.keyEnabled;
            opacitySlider.Value = (int)screenchan.Properties.Settings.Default.opacity;
            followCheckbox.Checked = screenchan.Properties.Settings.Default.followMouse;
            clickFramePreview.ImageLocation = screenchan.Properties.Settings.Default.clickFrame;
            frame1button.Enabled = typingCheckbox.Checked;
            frame2button.Enabled = typingCheckbox.Checked;
            frame2Preview.Enabled = typingCheckbox.Checked;
            frame1Preview.Enabled = typingCheckbox.Checked;
            clickframebutton.Enabled = clickCheckbox.Checked;
            clickFramePreview.Enabled = clickCheckbox.Checked;
            numericUpDown1.Enabled = idleCheckbox.Checked;
            idleframebutton.Enabled = idleCheckbox.Checked;
            idleFramePreview.Enabled = idleCheckbox.Checked;
            mainForm = (Form1)Application.OpenForms["Form1"];
            mainForm.Hide();
        }
        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/tanookitail");
        }
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start("https://github.com/tanookitail/screen-chan");
        }
        private void defaultimage_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;...";
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                defaultPreview.ImageLocation = dialog.FileName;
                Console.WriteLine(dialog.FileName);
            }
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            mainForm.Show();
        }

        private void Save()
        {
            screenchan.Properties.Settings.Default.defaultImage = defaultPreview.ImageLocation;
            screenchan.Properties.Settings.Default.frame1 = frame1Preview.ImageLocation;
            screenchan.Properties.Settings.Default.frame2 = frame2Preview.ImageLocation;
            screenchan.Properties.Settings.Default.typingReactive = typingCheckbox.Checked;
            screenchan.Properties.Settings.Default.idleReactive = idleCheckbox.Checked;
            screenchan.Properties.Settings.Default.idleFrame = idleFramePreview.ImageLocation;
            screenchan.Properties.Settings.Default.idleWait = numericUpDown1.Value;
            screenchan.Properties.Settings.Default.buttonURL = textBox2.Text;
            screenchan.Properties.Settings.Default.keyEnabled = keyCheck.Checked;
            screenchan.Properties.Settings.Default.keyColor = colorDialog1.Color;
            screenchan.Properties.Settings.Default.opacity = opacitySlider.Value;
            screenchan.Properties.Settings.Default.followMouse = followCheckbox.Checked;
            screenchan.Properties.Settings.Default.clickFrame = clickFramePreview.ImageLocation;
            screenchan.Properties.Settings.Default.clickReactive = clickCheckbox.Checked;
            screenchan.Properties.Settings.Default.Save();
            mainForm.updateImage();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            Save();
        }

        private void saveAndCloseButton_Click(object sender, EventArgs e)
        {
            Save();
            mainForm.Show();
            Close();
        }

        private void closeButton_Click(object sender, EventArgs e)
        {
            mainForm.Show();
            Close();
        }
        private void frame1button_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;...";
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                frame1Preview.ImageLocation = dialog.FileName;
                Console.WriteLine(dialog.FileName);
            }
        }

        private void frame2button_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;...";
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                frame2Preview.ImageLocation = dialog.FileName;
                Console.WriteLine(dialog.FileName);
            }
        }

        private void idleframebutton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;...";
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                idleFramePreview.ImageLocation = dialog.FileName;
                Console.WriteLine(dialog.FileName);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                button1.BackColor = colorDialog1.Color;
            }
        }

        private void clickframebutton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;...";
            DialogResult result = dialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                clickFramePreview.ImageLocation = dialog.FileName;
                Console.WriteLine(dialog.FileName);
            }
        }

        private void typingCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            frame1button.Enabled = typingCheckbox.Checked;
            frame2button.Enabled = typingCheckbox.Checked;
            frame2Preview.Enabled = typingCheckbox.Checked;
            frame1Preview.Enabled = typingCheckbox.Checked;
        }

        private void clickCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            clickframebutton.Enabled = clickCheckbox.Checked;
            clickFramePreview.Enabled = clickCheckbox.Checked;
        }

        private void idleCheckbox_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown1.Enabled= idleCheckbox.Checked;
            idleframebutton.Enabled= idleCheckbox.Checked;
            idleFramePreview.Enabled= idleCheckbox.Checked;
        }
    }
}
