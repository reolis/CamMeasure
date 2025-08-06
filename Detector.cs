using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace CamMeasure
{
    public class Detector
    {
        Capture Capture { get; set; }
        VideoCapture VideoCapture { get; set; }
        Mat Frame { get; set; }
        Bitmap Image { get; set; }

        public Detector()
        {
            Frame = new Mat();

            VideoCapture = new VideoCapture(1);
            if (!VideoCapture.IsOpened())
                throw new Exception("Не удалось открыть камеру.");
        }

        public Detector(Capture capture, Mat frame)
        {
            Capture = capture;
            Frame = frame;
        }

        public Bitmap Start()
        {
            if (VideoCapture != null)
            {
                VideoCapture.Read(Frame);
                if (Frame.Empty()) return null;

                Image = Frame.ToBitmap();
                return Image;
            }

            return null;
        }

        public void Release()
        {
            VideoCapture.Release();
        }
    }
}
