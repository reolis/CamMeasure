using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace CamMeasure
{
    public partial class Form1 : Form
    {
        Detector detector;
        Measure measure;

        bool isCalibrate = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            detector = new Detector();
            measure = new Measure();
            timer1.Enabled = true;
            timer1.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            double thres1 = trackBar1.Value;
            double thres2 = trackBar2.Value;
            double thres3 = trackBar3.Value;
            double thres4 = trackBar4.Value;

            pictureBox1.Image = measure.Calibrate(detector.Start().ToMat(), thres1, thres2, thres3, thres4, trackBar5.Value / 10f).Item1;
            if (pictureBox1.Image != null)
            {
                pictureBox2.Image = measure.Calibrate(((Bitmap)pictureBox1.Image).ToMat(), thres1, thres2, thres3, thres4, trackBar5.Value / 10f).Item2;
                if (isCalibrate)
                {
                    button5.Enabled = false;
                    isCalibrate = false;
                }

                if (!button5.Enabled)
                {
                    pictureBox1.Image = measure.MeasureObject(((Bitmap)pictureBox1.Image).ToMat(), thres1, thres2, thres3, thres4).Item3;
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer1.Enabled = false;
            timer1.Stop();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            isCalibrate = true;
        }

        private void trackBar5_Scroll(object sender, EventArgs e)
        {
            if (!button5.Enabled)
            {
                button5.Enabled = true;
            }

            richTextBox1.Text = (trackBar5.Value / 10f).ToString();
        }
    }
}
