using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace CamMeasure
{
    public class Measure
    {
        private const float realSizeMm = 50.0f;
        private float PixelsPerMm {  get; set; }
        public double CalculatedCoeff { get; set; }

        public (Bitmap, Bitmap) Calibrate(Mat frame, double threshold1, double threshold2, double threshold3, double threshold4, float pixelsPerMm)
        {
            PixelsPerMm = pixelsPerMm;

            Mat imgOrig = new Mat();
            imgOrig = frame.Clone();

            Mat gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);

            Mat thresh = new Mat();
            Cv2.Threshold(gray, thresh, threshold1, threshold2, ThresholdTypes.Binary);

            Mat edges = new Mat();
            Cv2.Canny(thresh, edges, threshold3, threshold4);

            Cv2.FindContours(thresh, out OpenCvSharp.Point[][] contours, out _, RetrievalModes.External, ContourApproximationModes.ApproxSimple);
            if (contours.Length == 0)
                return (null, null);

            var biggestContour = contours.OrderByDescending(c => Cv2.ContourArea(c)).First();

            var approx = Cv2.ApproxPolyDP(biggestContour, 0.02 * Cv2.ArcLength(biggestContour, true), true);
            if (approx.Length != 4)
                return (null, null);

            Point2f[] srcPoints = SortCorners(approx);

            Point2f[] dstPoints = new Point2f[]
            {
                new Point2f(0, 0),
                new Point2f((float)(realSizeMm * pixelsPerMm), 0),
                new Point2f((float)(realSizeMm * pixelsPerMm), (float)(realSizeMm * pixelsPerMm)),
                new Point2f(0, (float)(realSizeMm * pixelsPerMm))
            };

            OpenCvSharp.Size dstSize = new OpenCvSharp.Size((int)(realSizeMm * pixelsPerMm), (int)(realSizeMm * pixelsPerMm));

            Mat perspectiveMatrix = Cv2.GetPerspectiveTransform(srcPoints, dstPoints);

            Mat corrected = new Mat();
            Cv2.WarpPerspective(frame, corrected, perspectiveMatrix, dstSize);

            Rect boundingRect = Cv2.BoundingRect(biggestContour);

            Cv2.DrawContours(imgOrig, new OpenCvSharp.Point[][] { biggestContour }, -1, Scalar.Red, 2);
            Cv2.Rectangle(imgOrig, boundingRect, Scalar.Green, 2);

            double pxPerMm = pixelsPerMm;
            CalculatedCoeff = pxPerMm;

            return (imgOrig.ToBitmap(), thresh.ToBitmap());
        }

        private Point2f[] SortCorners(OpenCvSharp.Point[] corners)
        {
            var pts = corners.Select(p => new Point2f(p.X, p.Y)).ToArray();

            Point2f topLeft = pts.OrderBy(p => p.X + p.Y).First();
            Point2f bottomRight = pts.OrderByDescending(p => p.X + p.Y).First();
            Point2f topRight = pts.OrderBy(p => p.X - p.Y).First();
            Point2f bottomLeft = pts.OrderByDescending(p => p.X - p.Y).First();

            return new Point2f[] { topLeft, topRight, bottomRight, bottomLeft };
        }

        public double CalculateCoeff(Mat corrected, double knownWidthMm)
        {
            double pxPerMm = corrected.Width / knownWidthMm;
            return pxPerMm;
        }

        public (double widthMm, double heightMm, Bitmap) MeasureObject(Mat frame, double threshold1, double threshold2, double threshold3, double threshold4)
        {
            Mat gray = new Mat();
            Cv2.CvtColor(frame, gray, ColorConversionCodes.BGR2GRAY);

            Mat thresh = new Mat();
            Cv2.Threshold(gray, thresh, threshold1, threshold2, ThresholdTypes.Binary);

            Mat edges = new Mat();
            Cv2.Canny(thresh, edges, threshold3, threshold4);

            Cv2.FindContours(edges, out OpenCvSharp.Point[][] contours, out HierarchyIndex[] hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            if (contours.Length == 0)
                return (0, 0, null);

            OpenCvSharp.Point[] biggestContour = contours.OrderByDescending(c => Cv2.ContourArea(c)).First();

            Rect boundingRect = Cv2.BoundingRect(biggestContour);

            RotatedRect minRect = Cv2.MinAreaRect(biggestContour);

            double widthMm = minRect.BoundingRect().Width / CalculatedCoeff;
            double heightMm = minRect.BoundingRect().Height / CalculatedCoeff;

            Cv2.PutText(frame, $"Width: {Math.Round(widthMm, 2)}mm, Height: {Math.Round(heightMm, 2)}mm;", new OpenCvSharp.Point(boundingRect.X, boundingRect.Y - 10), HersheyFonts.HersheySimplex, 0.75, Scalar.Red);

            return (widthMm, heightMm, frame.ToBitmap());
        }

        double Distance(Point2f p1, Point2f p2) => Math.Sqrt(Math.Pow(p1.X - p2.X, 2) + Math.Pow(p1.Y - p2.Y, 2));
    }
}
