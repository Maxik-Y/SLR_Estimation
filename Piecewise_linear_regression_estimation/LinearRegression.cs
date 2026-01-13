using MathNet.Numerics.Distributions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Piecewise_linear_regression_estimation
{
    internal class LinearRegression
    {
        private static List<Tuple<double, double>> coefficients = new List<Tuple<double, double>>();
        private static List<double> data_y_res = new List<double>();
        private static double elapsedTime;

        public static void LoadData(List<double> x, List<double> y)
        {
            if (x.Count == 0 || y.Count == 0)
                return;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            Compute(x, y);
            stopwatch.Stop();
            elapsedTime = stopwatch.Elapsed.TotalMilliseconds;
            stopwatch.Reset();
        }
        public static double GeteLapsedTime()
        {
            return elapsedTime;
        }

        private static void Compute(List<double> data_x, List<double> data_y)
        {
            if (data_x.Count == 0 || data_y.Count == 0)
                return;

            int n = data_x.Count;
            double sumX = data_x.Sum();
            double sumY = data_y.Sum();
            double sumXY = data_x.Zip(data_y, (xi, yi) => xi * yi).Sum();
            double sumX2 = data_x.Sum(x => x * x);

            double denominator = n * sumX2 - sumX * sumX;
            if (denominator == 0)
                throw new InvalidOperationException("Denominator is zero. Can't compute regression.");

            double a = (n * sumXY - sumX * sumY) / denominator;
            double b = (sumY * sumX2 - sumX * sumXY) / denominator;

            coefficients.Clear();
            coefficients.Add(new Tuple<double, double>(a, b));
            data_y_res.Clear();

            data_y_res = data_x.Select(x => a * x + b).ToList();
        }

        public static (List<double> LowerBounds, List<double> UpperBounds) GetConfidenceBands(
                    double[] xValues,
                    double[] yValues,
                    double confidenceLevel = 0.95)
        {
            if (xValues.Length != yValues.Length)
                throw new ArgumentException("xValues and yValues must have the same length.");

            int n = xValues.Length;

            double[] residuals = yValues.Zip(data_y_res, (y, pred) => y - pred).ToArray();
            double se = Math.Sqrt(residuals.Sum(r => r * r) / (n - 2));

            double alpha = 1 - confidenceLevel;
            var tDistribution = new StudentT(location: 0, scale: 1, freedom: n - 2);
            double tValue = tDistribution.InverseCumulativeDistribution(1 - alpha / 2);

            double[] lowerBounds = new double[n];
            double[] upperBounds = new double[n];

            for (int i = 0; i < n; i++)
            {
                double margin = tValue * se * Math.Sqrt(1 + 1.0 / n);
                lowerBounds[i] = data_y_res[i] - margin;
                upperBounds[i] = data_y_res[i] + margin;
            }

            return (lowerBounds.ToList(), upperBounds.ToList());
        }

        public static (double R2, double RMSE) EvaluateModel(double[] xValues, double[] yValues)
        {
            if (xValues.Length != yValues.Length)
                throw new ArgumentException("xValues and yValues must have the same length.");

            double meanY = yValues.Average();

            double sse = 0;
            double sst = 0;

            for (int i = 0; i < yValues.Length; i++)
            {
                double residual = yValues[i] - data_y_res[i];
                sse += residual * residual;

                double totalDeviation = yValues[i] - meanY;
                sst += totalDeviation * totalDeviation;
            }

            double r2 = 1 - (sse / sst);

            double rmse = Math.Sqrt(sse / yValues.Length);

            return (R2: r2, RMSE: rmse);
        }

        public static Tuple<double, double> GetCoefficients()
        {
            return coefficients.FirstOrDefault();
        }

        public static List<double> GetYRes()
        {
            return new List<double>(data_y_res);
        }
    }
}
